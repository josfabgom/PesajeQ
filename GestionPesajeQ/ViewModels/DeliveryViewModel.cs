using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GestionPesajeQ.Data;
using GestionPesajeQ.Models;
using GestionPesajeQ.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace GestionPesajeQ.ViewModels
{
    public partial class DeliveryViewModel : ObservableObject
    {
        private readonly AppDbContext _context;
        private readonly IStockService _stockService;

        [ObservableProperty]
        private ObservableCollection<Shipment> _pendingShipments = new();

        [ObservableProperty]
        private ObservableCollection<Dispatch> _activeDispatches = new();

        [ObservableProperty]
        private Dispatch? _selectedDispatch;

        [ObservableProperty]
        private Shipment? _selectedShipment;

        [ObservableProperty]
        private decimal _totalPendingWeight;

        [ObservableProperty]
        private decimal _totalInTransitWeight;

        [ObservableProperty]
        private ObservableCollection<Truck> _trucks = new();

        [ObservableProperty]
        private ObservableCollection<Driver> _drivers = new();

        [ObservableProperty]
        private Truck? _selectedDeliveryTruck;

        [ObservableProperty]
        private Driver? _selectedDeliveryDriver;

        [ObservableProperty]
        private bool _isBusy;

        public DeliveryViewModel(AppDbContext context, IStockService stockService)
        {
            _context = context;
            _stockService = stockService;
            LoadShipmentsCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadShipments()
        {
            try
            {
                IsBusy = true;

                // Pending Individual Shipments
                var pendingList = await _context.Shipments
                    .Include(s => s.OriginBranch)
                    .Include(s => s.DestinationBranch)
                    .Where(s => s.Status == ShipmentStatus.Created)
                    .OrderByDescending(s => s.Date)
                    .ToListAsync();

                PendingShipments = new ObservableCollection<Shipment>(pendingList);
                TotalPendingWeight = PendingShipments.Sum(s => s.TotalWeight);

                // Dispatches (Hoja de Ruta)
                var dispatchList = await _context.Dispatches
                    .Include(d => d.Truck)
                    .Include(d => d.Driver)
                    .Include(d => d.Shipments).ThenInclude(s => s.DestinationBranch)
                    .OrderByDescending(d => d.CreatedAt)
                    .Take(30)
                    .ToListAsync();

                ActiveDispatches = new ObservableCollection<Dispatch>(dispatchList);
                TotalInTransitWeight = ActiveDispatches
                    .Where(d => d.Status == DispatchStatus.InTransit)
                    .Sum(d => d.TotalWeight);

                Trucks = new ObservableCollection<Truck>(await _context.Trucks.Where(t => t.IsActive).ToListAsync());
                Drivers = new ObservableCollection<Driver>(await _context.Drivers.Where(d => d.IsActive).ToListAsync());
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error al cargar despachos: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task CreateDispatch()
        {
            var selected = PendingShipments.Where(s => s.IsSelected).ToList();
            if (!selected.Any())
            {
                System.Windows.MessageBox.Show("Seleccione al menos un remito de la lista de pendientes.", "Validación");
                return;
            }

            if (SelectedDeliveryTruck == null || SelectedDeliveryDriver == null)
            {
                System.Windows.MessageBox.Show("Debe seleccionar un Camión y un Chofer para el armado del despacho.", "Validación");
                return;
            }

            try
            {
                string dispatchNumber = $"HR-{(await _context.Dispatches.CountAsync() + 1):D6}";

                var dispatch = new Dispatch
                {
                    DispatchNumber = dispatchNumber,
                    TruckId = SelectedDeliveryTruck.Id,
                    DriverId = SelectedDeliveryDriver.Id,
                    CreatedAt = DateTime.Now,
                    TotalWeight = selected.Sum(s => s.TotalWeight),
                    Status = DispatchStatus.InTransit
                };

                foreach (var s in selected)
                {
                    s.Status = ShipmentStatus.InTransit;
                    s.TruckId = SelectedDeliveryTruck.Id;
                    s.DriverId = SelectedDeliveryDriver.Id;
                    s.ShippedAt = DateTime.Now;
                    dispatch.Shipments.Add(s);
                }

                _context.Dispatches.Add(dispatch);
                await _context.SaveChangesAsync();

                System.Windows.MessageBox.Show($"Despacho {dispatchNumber} (Hoja de Ruta) generado con éxito.", "Éxito");
                await LoadShipments();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error al generar despacho: {ex.Message}", "Error");
            }
        }

        [RelayCommand]
        private async Task ConfirmDispatchArrival(Dispatch? dispatch)
        {
            if (dispatch == null) return;
            if (dispatch.Status != DispatchStatus.InTransit) return;

            var result = System.Windows.MessageBox.Show(
                $"¿Confirmar arribo y entrega de todos los remitos asociados al despacho {dispatch.DispatchNumber}?",
                "Confirmar Entrega",
                System.Windows.MessageBoxButton.YesNo);

            if (result == System.Windows.MessageBoxResult.Yes)
            {
                try
                {
                    dispatch.Status = DispatchStatus.Delivered;

                    // Update all shipments in this dispatch
                    var shipments = await _context.Shipments
                        .Include(s => s.Items)
                        .Where(s => s.DispatchId == dispatch.Id)
                        .ToListAsync();

                    foreach (var s in shipments)
                    {
                        if (s.Status == ShipmentStatus.InTransit)
                        {
                            s.Status = ShipmentStatus.Delivered;
                            s.DeliveredAt = DateTime.Now;

                            // Register Stock Entry for each item
                            foreach (var item in s.Items)
                            {
                                await _stockService.RegisterMovementAsync(
                                    item.ProductId,
                                    s.DestinationBranchId,
                                    MovementType.TransferIn,
                                    item.Weight,
                                    s.ShipmentNumber,
                                    $"Ingreso por arribo de Hoja de Ruta {dispatch.DispatchNumber}",
                                    "Sistema"
                                );
                            }
                        }
                    }

                    await _context.SaveChangesAsync();
                    await LoadShipments();
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show($"Error al confirmar entrega: {ex.Message}", "Error");
                }
            }
        }
    }
}
