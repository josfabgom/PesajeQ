using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GestionPesajeQ.Data;
using GestionPesajeQ.Models;
using GestionPesajeQ.Services;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace GestionPesajeQ.ViewModels
{
    public partial class ShipmentControlViewModel : ObservableObject
    {
        private readonly AppDbContext _context;
        private readonly IStockService _stockService;

        [ObservableProperty]
        private ObservableCollection<Shipment> _recentShipments = new();

        [ObservableProperty]
        private Shipment? _selectedShipment;

        public ShipmentControlViewModel(AppDbContext context, IStockService stockService)
        {
            _context = context;
            _stockService = stockService;
            LoadShipmentsCommand.Execute(null);
        }

        [ObservableProperty]
        private bool _isBusy;

        [RelayCommand]
        private async Task LoadShipments()
        {
            try
            {
                IsBusy = true;
                var shipments = await _context.Shipments
                    .Include(s => s.OriginBranch)
                    .Include(s => s.DestinationBranch)
                    .Include(s => s.Truck)
                    .Include(s => s.Driver)
                    .Include(s => s.Items)
                        .ThenInclude(i => i.Product)
                    .OrderByDescending(s => s.Date)
                    .Take(50)
                    .ToListAsync();

                RecentShipments = new ObservableCollection<Shipment>(shipments);
            }
            catch (System.Exception ex)
            {
                System.Windows.MessageBox.Show($"Error al cargar remitos: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task ReturnShipment(Shipment? shipment)
        {
            if (shipment == null) return;
            if (shipment.Status == ShipmentStatus.Returned || shipment.Status == ShipmentStatus.Canceled) return;

            var result = System.Windows.MessageBox.Show(
                $"¿Confirma la devolución TOTAL del remito {shipment.ShipmentNumber}? Esto devolverá todo el stock a la sucursal de origen.",
                "Confirmar Devolución",
                System.Windows.MessageBoxButton.YesNo);

            if (result == System.Windows.MessageBoxResult.Yes)
            {
                try
                {
                    bool wasDelivered = shipment.Status == ShipmentStatus.Delivered;
                    shipment.Status = ShipmentStatus.Returned;

                    foreach (var item in shipment.Items)
                    {
                        if (item.IsReturned) continue; // Already returned individually

                        // 1. If it was delivered, remove from destination
                        if (wasDelivered)
                        {
                            await _stockService.RegisterMovementAsync(
                                item.ProductId,
                                shipment.DestinationBranchId,
                                MovementType.Exit,
                                item.Weight,
                                shipment.ShipmentNumber,
                                "Devolución total de remito (Salida de Destino)",
                                "Sistema"
                            );
                        }

                        // 2. Return to origin (Incoming adjustment/Entry)
                        await _stockService.RegisterMovementAsync(
                            item.ProductId,
                            shipment.OriginBranchId ?? 1,
                            MovementType.Entry,
                            item.Weight,
                            shipment.ShipmentNumber,
                            "Devolución total de remito (Re-ingreso a Origen)",
                            "Sistema"
                        );

                        item.IsReturned = true;
                        item.ReturnedAt = System.DateTime.Now;
                    }

                    await _context.SaveChangesAsync();
                    await LoadShipments();
                }
                catch (System.Exception ex)
                {
                    System.Windows.MessageBox.Show($"Error al procesar devolución: {ex.Message}");
                }
            }
        }

        [RelayCommand]
        private async Task ReturnItem(ShipmentItem? item)
        {
            if (item == null || item.IsReturned) return;

            // Re-load shipment to get context
            var shipment = await _context.Shipments
                .Include(s => s.OriginBranch)
                .Include(s => s.DestinationBranch)
                .FirstOrDefaultAsync(s => s.Id == item.ShipmentId);

            if (shipment == null) return;

            var result = System.Windows.MessageBox.Show(
                $"¿Confirma la devolución de este item ({item.Product?.Description})? El stock se devolverá a la sucursal de origen.",
                "Devolución de Item",
                System.Windows.MessageBoxButton.YesNo);

            if (result == System.Windows.MessageBoxResult.Yes)
            {
                try
                {
                    bool wasDelivered = shipment.Status == ShipmentStatus.Delivered;

                    // 1. If delivered, remove from destination
                    if (wasDelivered)
                    {
                        await _stockService.RegisterMovementAsync(
                            item.ProductId,
                            shipment.DestinationBranchId,
                            MovementType.Exit,
                            item.Weight,
                            shipment.ShipmentNumber,
                            $"Devolución parcial - Item {item.Product?.Description} (Salida de Destino)",
                            "Sistema"
                        );
                    }

                    // 2. Return to origin
                    await _stockService.RegisterMovementAsync(
                        item.ProductId,
                        shipment.OriginBranchId ?? 1,
                        MovementType.Entry,
                        item.Weight,
                        shipment.ShipmentNumber,
                        $"Devolución parcial - Item {item.Product?.Description} (Re-ingreso a Origen)",
                        "Sistema"
                    );

                    item.IsReturned = true;
                    item.ReturnedAt = System.DateTime.Now;

                    await _context.SaveChangesAsync();
                    await LoadShipments();
                }
                catch (System.Exception ex)
                {
                    System.Windows.MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }
    }
}
