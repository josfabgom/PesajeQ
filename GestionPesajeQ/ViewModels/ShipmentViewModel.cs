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
        private ObservableCollection<IssuancePoint> _issuancePoints = new();

        [ObservableProperty]
        private Branch? _selectedOriginBranch;

        [ObservableProperty]
        private Branch? _selectedDestinationBranch;

        [ObservableProperty]
        private Product? _selectedProduct;

        [ObservableProperty]
        private PrePackedItem? _selectedPrePackedItem;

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
        private readonly IStockService _stockService;
        private readonly ISettingsService _settingsService;

        [ObservableProperty]
        private DateTime _currentExpiryDate = DateTime.Now.AddMonths(6);

        [ObservableProperty]
        private decimal _totalWeight;

        public ShipmentViewModel(AppDbContext context, IScaleService scaleService, IPrintService printService, IAuditService auditService, IStockService stockService, ISettingsService settingsService)
        {
            _context = context;
            _scaleService = scaleService;
            _printService = printService;
            _auditService = auditService;
            _stockService = stockService;
            _settingsService = settingsService;
            LoadDataCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadData()
        {
            var branchList = await _context.Branches.ToListAsync();
            var productList = await _context.Products.Where(p => p.IsActive).ToListAsync();
            var truckList = await _context.Trucks.ToListAsync();
            var driverList = await _context.Drivers.ToListAsync();
            var pointList = await _context.IssuancePoints.ToListAsync();
            var prePackedList = await _context.PrePackedItems
                .Include(i => i.Product)
                .Where(i => !i.IsShipped)
                .ToListAsync();

            Branches = new ObservableCollection<Branch>(branchList);
            Products = new ObservableCollection<Product>(productList);
            IssuancePoints = new ObservableCollection<IssuancePoint>(pointList);
            AvailablePrePackedItems = new ObservableCollection<PrePackedItem>(prePackedList);

            // Auto-configure from PuestoPC settings
            var machineConfig = await _settingsService.GetPuestoPCAsync(Environment.MachineName);
            if (machineConfig != null)
            {
                if (machineConfig.IssuancePointId != null)
                {
                    SelectedIssuancePoint = IssuancePoints.FirstOrDefault(p => p.Id == machineConfig.IssuancePointId);
                }

                if (machineConfig.Balanza != null)
                {
                    _scaleService.PortName = machineConfig.Balanza.PortName;
                    // Note: BaudRate could be passed to scale service if it supported it
                }
            }

            // Fallback for Issuance Point
            if (SelectedIssuancePoint == null)
            {
                SelectedIssuancePoint = IssuancePoints.FirstOrDefault(p => p.DesktopName == System.Environment.MachineName)
                                       ?? IssuancePoints.FirstOrDefault();
            }

            UpdatePreviewNumber();

            if (!Branches.Any())
            {
                var defaultBranch = new Branch { Name = "Sucursal Central", Code = "CEN", Address = "Calle Falsa 123" };
                _context.Branches.Add(defaultBranch);
                await _context.SaveChangesAsync();
                Branches.Add(defaultBranch);
            }

            if (SelectedOriginBranch == null)
            {
                var settings = await _settingsService.GetSystemSettingsAsync();
                if (settings.DefaultOriginBranchId != null)
                {
                    SelectedOriginBranch = Branches.FirstOrDefault(b => b.Id == settings.DefaultOriginBranchId);
                }

                // Fallback if no settings or branch not found
                if (SelectedOriginBranch == null)
                    SelectedOriginBranch = Branches.FirstOrDefault();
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
        private async Task AddItemToShipment()
        {
            if (SelectedProduct == null || CurrentScaleWeight <= 0) return;
            var newItem = new ShipmentItem { ProductId = SelectedProduct.Id, Product = SelectedProduct, Weight = CurrentScaleWeight, WeighedAt = DateTime.Now, Batch = CurrentBatch, ExpiryDate = CurrentExpiryDate, OperatorName = "Admin" };
            CurrentShipmentItems.Add(newItem);
            UpdateTotals();
            if (SelectedDestinationBranch != null) await _printService.PrintItemTicketAsync(newItem, SelectedDestinationBranch.Name);
            CurrentScaleWeight = 0;
            SelectedProduct = null;
        }

        [RelayCommand]
        private async Task AddPrePackedItem()
        {
            if (SelectedPrePackedItem == null || SelectedPrePackedItem.Product == null) return;
            var newItem = new ShipmentItem { ProductId = SelectedPrePackedItem.ProductId, Product = SelectedPrePackedItem.Product, Weight = SelectedPrePackedItem.Weight, WeighedAt = DateTime.Now, Batch = "PRE-" + SelectedPrePackedItem.Barcode, ExpiryDate = DateTime.Now.AddMonths(3), OperatorName = "Pre-Packing" };
            CurrentShipmentItems.Add(newItem);
            SelectedPrePackedItem.IsShipped = true;
            AvailablePrePackedItems.Remove(SelectedPrePackedItem);
            UpdateTotals();
            if (SelectedDestinationBranch != null) await _printService.PrintItemTicketAsync(newItem, SelectedDestinationBranch.Name);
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

            if (SelectedOriginBranch == null)
            {
                System.Windows.MessageBox.Show("Debe seleccionar una Sucursal de Origen.", "Validación");
                return;
            }

            if (SelectedDestinationBranch == null)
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
                    OriginBranchId = SelectedOriginBranch.Id,
                    DestinationBranchId = SelectedDestinationBranch.Id,
                    TotalWeight = TotalWeight,
                    IssuancePointId = SelectedIssuancePoint.Id,
                    Items = CurrentShipmentItems.ToList()
                };

                _context.Shipments.Add(shipment);
                await _context.SaveChangesAsync();

                // STOCK: Register Exit from Origin immediately upon assembly
                foreach (var item in shipment.Items)
                {
                    await _stockService.RegisterMovementAsync(
                        item.ProductId,
                        shipment.OriginBranchId ?? 1,
                        MovementType.TransferOut,
                        item.Weight,
                        shipment.ShipmentNumber,
                        $"Salida por armado de remito a {SelectedDestinationBranch.Name}",
                        "Sistema"
                    );
                }

                await _auditService.LogAsync("Generación de Remito", "Logística", $"Remito {proposedNumber} guardado con éxito.");

                System.Windows.MessageBox.Show($"Remito {proposedNumber} finalizado y guardado con éxito.", "Éxito");

                // CLEAR ALL FIELDS
                CurrentShipmentItems.Clear();
                TotalWeight = 0;
                SelectedDestinationBranch = null;
                SelectedOriginBranch = null;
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
