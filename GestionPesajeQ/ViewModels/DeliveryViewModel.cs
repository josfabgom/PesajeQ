using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GestionPesajeQ.Data;
using GestionPesajeQ.Models;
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

        [ObservableProperty]
        private ObservableCollection<Shipment> _pendingShipments = new();

        [ObservableProperty]
        private ObservableCollection<Shipment> _dispatchedShipments = new();

        [ObservableProperty]
        private Shipment? _selectedShipment;

        [ObservableProperty]
        private Shipment? _selectedDispatchedShipment;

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

        public DeliveryViewModel(AppDbContext context)
        {
            _context = context;
            LoadShipmentsCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadShipments()
        {
            try
            {
                IsBusy = true;
                var allShipments = await _context.Shipments
                    .Include(s => s.OriginBranch)
                    .Include(s => s.DestinationBranch)
                    .Include(s => s.Truck)
                    .Include(s => s.Driver)
                    .OrderByDescending(s => s.Date)
                    .ToListAsync();

                PendingShipments = new ObservableCollection<Shipment>(
                    allShipments.Where(s => s.Status == ShipmentStatus.Created));

                DispatchedShipments = new ObservableCollection<Shipment>(
                    allShipments.Where(s => s.Status == ShipmentStatus.InTransit || s.Status == ShipmentStatus.Delivered));

                TotalPendingWeight = PendingShipments.Sum(s => s.TotalWeight);
                TotalInTransitWeight = DispatchedShipments
                    .Where(s => s.Status == ShipmentStatus.InTransit)
                    .Sum(s => s.TotalWeight);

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
        private async Task DispatchShipment()
        {
            if (SelectedShipment == null)
            {
                System.Windows.MessageBox.Show("Seleccione un remito para despachar.", "Validación");
                return;
            }

            if (SelectedDeliveryTruck == null || SelectedDeliveryDriver == null)
            {
                System.Windows.MessageBox.Show("Debe seleccionar un Camión y un Chofer para el despacho.", "Validación");
                return;
            }

            SelectedShipment.TruckId = SelectedDeliveryTruck.Id;
            SelectedShipment.DriverId = SelectedDeliveryDriver.Id;
            SelectedShipment.Status = ShipmentStatus.InTransit;
            SelectedShipment.ShippedAt = DateTime.Now;
            _context.Entry(SelectedShipment).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            await LoadShipments();
        }

        [RelayCommand]
        private async Task ConfirmDelivery()
        {
            var shipment = SelectedDispatchedShipment ?? SelectedShipment;
            if (shipment == null) return;

            if (shipment.Status != ShipmentStatus.InTransit)
            {
                System.Windows.MessageBox.Show("Solo se pueden confirmar remitos que estén 'En Tránsito'.", "Validación");
                return;
            }

            shipment.Status = ShipmentStatus.Delivered;
            shipment.DeliveredAt = DateTime.Now;
            _context.Entry(shipment).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            await LoadShipments();
        }

        [RelayCommand]
        private async Task DispatchAllPending()
        {
            if (SelectedDeliveryTruck == null || SelectedDeliveryDriver == null)
            {
                System.Windows.MessageBox.Show("Debe seleccionar un Camión y un Chofer para el despacho.", "Validación");
                return;
            }

            // Despachar todos los remitos pendientes que esten en la lista superior.
            var shipmentsToDispatch = PendingShipments.ToList();

            if (!shipmentsToDispatch.Any()) return;

            var result = System.Windows.MessageBox.Show(
                $"¿Desea despachar COMPLETAMENTE los {shipmentsToDispatch.Count} remitos al camión {SelectedDeliveryTruck.LicensePlate}?",
                "Despacho Masivo",
                System.Windows.MessageBoxButton.YesNo);

            if (result == System.Windows.MessageBoxResult.Yes)
            {
                foreach (var shipment in shipmentsToDispatch)
                {
                    shipment.TruckId = SelectedDeliveryTruck.Id;
                    shipment.DriverId = SelectedDeliveryDriver.Id;
                    shipment.Status = ShipmentStatus.InTransit;
                    shipment.ShippedAt = DateTime.Now;
                    _context.Entry(shipment).State = EntityState.Modified;
                }
                await _context.SaveChangesAsync();
                await LoadShipments();
            }
        }
    }
}
