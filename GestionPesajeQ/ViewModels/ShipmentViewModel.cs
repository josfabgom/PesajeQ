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
    public partial class ShipmentViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<Branch> _branches = new();

        [ObservableProperty]
        private ObservableCollection<Product> _products = new();

        [ObservableProperty]
        private ObservableCollection<PrePackedItem> _availablePrePackedItems = new();

        [ObservableProperty]
        private ObservableCollection<ShipmentItem> _currentShipmentItems = new();

        [ObservableProperty]
        private ObservableCollection<Truck> _trucks = new();

        [ObservableProperty]
        private ObservableCollection<Driver> _drivers = new();

        [ObservableProperty]
        private ObservableCollection<IssuancePoint> _issuancePoints = new();

        [ObservableProperty]
        private Branch? _selectedBranch;

        [ObservableProperty]
        private Product? _selectedProduct;

        [ObservableProperty]
        private PrePackedItem? _selectedPrePackedItem;

        [ObservableProperty]
        private Truck? _selectedTruck;

        [ObservableProperty]
        private Driver? _selectedDriver;

        [ObservableProperty]
        private IssuancePoint? _selectedIssuancePoint;

        [ObservableProperty]
        private string _shipmentNumber = string.Empty;

        [ObservableProperty]
        private decimal _currentScaleWeight;

        [ObservableProperty]
        private bool _isScaleBusy;

        [ObservableProperty]
        private string _currentBatch = string.Empty;

        private readonly AppDbContext _context;
        private readonly IScaleService _scaleService;
        private readonly IPrintService _printService;
        private readonly IAuditService _auditService;

        [ObservableProperty]
        private DateTime _currentExpiryDate = DateTime.Now.AddMonths(6);

        [ObservableProperty]
        private decimal _totalWeight;

        public ShipmentViewModel(AppDbContext context, IScaleService scaleService, IPrintService printService, IAuditService auditService)
        {
            _context = context;
            _scaleService = scaleService;
            _printService = printService;
            _auditService = auditService;
            LoadDataCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadData()
        {
            var branchList = await _context.Branches.ToListAsync();
            var productList = await _context.Products.ToListAsync();
            var truckList = await _context.Trucks.ToListAsync();
            var driverList = await _context.Drivers.ToListAsync();
            var pointList = await _context.IssuancePoints.ToListAsync();
            var prePackedList = await _context.PrePackedItems
                .Include(i => i.Product)
                .Where(i => !i.IsShipped)
                .ToListAsync();

            Branches = new ObservableCollection<Branch>(branchList);
            Products = new ObservableCollection<Product>(productList);
            Trucks = new ObservableCollection<Truck>(truckList);
            Drivers = new ObservableCollection<Driver>(driverList);
            IssuancePoints = new ObservableCollection<IssuancePoint>(pointList);
            AvailablePrePackedItems = new ObservableCollection<PrePackedItem>(prePackedList);

            // Auto-select Issuance Point by MachineName
            SelectedIssuancePoint = IssuancePoints.FirstOrDefault(p => p.DesktopName == System.Environment.MachineName)
                                   ?? IssuancePoints.FirstOrDefault();

            UpdatePreviewNumber();

            if (!Branches.Any())
            {
                var defaultBranch = new Branch { Name = "Sucursal Central", Code = "CEN", Address = "Calle Falsa 123" };
                _context.Branches.Add(defaultBranch);
                await _context.SaveChangesAsync();
                Branches.Add(defaultBranch);
            }
        }

        private void UpdatePreviewNumber()
        {
            if (SelectedIssuancePoint != null)
            {
                int next = SelectedIssuancePoint.LastShipmentNumber + 1;
                ShipmentNumber = $"{SelectedIssuancePoint.Number:D4}-{next:D8}";
            }
            else
            {
                ShipmentNumber = "0000-00000000";
            }
        }

        partial void OnSelectedIssuancePointChanged(IssuancePoint? value) => UpdatePreviewNumber();

        [RelayCommand]
        private async Task ReadWeight()
        {
            if (SelectedProduct == null) return;
            IsScaleBusy = true;
            try { CurrentScaleWeight = await _scaleService.GetCurrentWeightAsync(); }
            finally { IsScaleBusy = false; }
        }

        [RelayCommand]
        private void AddItemToShipment()
        {
            if (SelectedProduct == null || CurrentScaleWeight <= 0) return;
            var newItem = new ShipmentItem { ProductId = SelectedProduct.Id, Product = SelectedProduct, Weight = CurrentScaleWeight, WeighedAt = DateTime.Now, Batch = CurrentBatch, ExpiryDate = CurrentExpiryDate, OperatorName = "Admin" };
            CurrentShipmentItems.Add(newItem);
            UpdateTotals();
            if (SelectedBranch != null) _printService.PrintItemTicket(newItem, SelectedBranch.Name);
            CurrentScaleWeight = 0;
            SelectedProduct = null;
        }

        [RelayCommand]
        private void AddPrePackedItem()
        {
            if (SelectedPrePackedItem == null || SelectedPrePackedItem.Product == null) return;
            var newItem = new ShipmentItem { ProductId = SelectedPrePackedItem.ProductId, Product = SelectedPrePackedItem.Product, Weight = SelectedPrePackedItem.Weight, WeighedAt = DateTime.Now, Batch = "PRE-" + SelectedPrePackedItem.Barcode, ExpiryDate = DateTime.Now.AddMonths(3), OperatorName = "Pre-Packing" };
            CurrentShipmentItems.Add(newItem);
            SelectedPrePackedItem.IsShipped = true;
            AvailablePrePackedItems.Remove(SelectedPrePackedItem);
            UpdateTotals();
            if (SelectedBranch != null) _printService.PrintItemTicket(newItem, SelectedBranch.Name);
            SelectedPrePackedItem = null;
        }

        private void UpdateTotals() => TotalWeight = CurrentShipmentItems.Sum(x => x.Weight);

        [RelayCommand]
        private async Task SaveShipment()
        {
            if (SelectedIssuancePoint == null)
            {
                System.Windows.MessageBox.Show("Debe seleccionar un Punto de Emisión.", "Validación");
                return;
            }

            if (SelectedBranch == null)
            {
                System.Windows.MessageBox.Show("Debe seleccionar una Sucursal de Destino.", "Validación");
                return;
            }

            if (!CurrentShipmentItems.Any())
            {
                System.Windows.MessageBox.Show("El remito debe tener al menos un artículo.", "Validación");
                return;
            }

            try
            {
                string proposedNumber = $"{SelectedIssuancePoint.Number:D4}-{SelectedIssuancePoint.LastShipmentNumber + 1:D8}";

                // Check for duplicate Shipment Number
                bool exists = await _context.Shipments.AnyAsync(s => s.ShipmentNumber == proposedNumber);
                if (exists)
                {
                    System.Windows.MessageBox.Show($"El número de remito {proposedNumber} ya existe en el sistema. Revise el contador del Punto de Emisión.", "Error de Duplicidad");
                    return;
                }

                // Increment sequence
                SelectedIssuancePoint.LastShipmentNumber++;
                _context.Entry(SelectedIssuancePoint).State = EntityState.Modified;

                var shipment = new Shipment
                {
                    ShipmentNumber = proposedNumber,
                    Date = DateTime.Now,
                    DestinationBranchId = SelectedBranch.Id,
                    TotalWeight = TotalWeight,
                    TruckId = SelectedTruck?.Id,
                    DriverId = SelectedDriver?.Id,
                    IssuancePointId = SelectedIssuancePoint.Id,
                    Items = CurrentShipmentItems.ToList()
                };

                _context.Shipments.Add(shipment);
                await _context.SaveChangesAsync();

                await _auditService.LogAsync("Generación de Remito", "Logística", $"Remito {proposedNumber} guardado con éxito.");

                if (SelectedTruck != null && SelectedDriver != null)
                {
                    _printService.PrintRouteSheet(SelectedTruck, SelectedDriver, new List<Shipment> { shipment });
                }

                System.Windows.MessageBox.Show($"Remito {proposedNumber} finalizado y guardado con éxito.", "Éxito");

                // CLEAR ALL FIELDS
                CurrentShipmentItems.Clear();
                TotalWeight = 0;
                SelectedBranch = null;
                SelectedTruck = null;
                SelectedDriver = null;
                SelectedProduct = null;
                CurrentBatch = string.Empty;
                CurrentScaleWeight = 0;

                await LoadData();
                UpdatePreviewNumber();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error al guardar el remito: {ex.Message}", "Error");
            }
        }

        [RelayCommand]
        private void RemoveItem(ShipmentItem item) { CurrentShipmentItems.Remove(item); UpdateTotals(); }
    }
}
