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
    public partial class StockViewModel : ObservableObject
    {
        private readonly AppDbContext _context;
        private readonly IStockService _stockService;
        private readonly ISettingsService _settingsService;

        [ObservableProperty]
        private ObservableCollection<Stock> _currentStocks = new();

        [ObservableProperty]
        private ObservableCollection<StockMovement> _recentMovements = new();

        [ObservableProperty]
        private ObservableCollection<StockSummaryItem> _productSummaries = new();

        [ObservableProperty]
        private decimal _totalStockWeight;

        [ObservableProperty]
        private ObservableCollection<Branch> _branches = new();

        [ObservableProperty]
        private ObservableCollection<Product> _products = new();

        [ObservableProperty]
        private Branch? _selectedBranch;

        [ObservableProperty]
        private Product? _selectedProduct;

        [ObservableProperty]
        private decimal _entryWeight;

        [ObservableProperty]
        private string _entryNote = string.Empty;

        [ObservableProperty]
        private MovementType _selectedMovementType = MovementType.Entry;

        public MovementType[] AvailableMovementTypes => new[] { MovementType.Entry, MovementType.Exit, MovementType.Adjustment };

        [ObservableProperty]
        private bool _isBusy;

        public StockViewModel(AppDbContext context, IStockService stockService, ISettingsService settingsService)
        {
            _context = context;
            _stockService = stockService;
            _settingsService = settingsService;
            LoadDataCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadData()
        {
            IsBusy = true;
            try
            {
                var stockList = await _context.Stocks
                    .Include(s => s.Product)
                    .Include(s => s.Branch)
                    .OrderBy(s => s.Branch!.Name)
                    .ThenBy(s => s.Product!.Description)
                    .ToListAsync();

                CurrentStocks = new ObservableCollection<Stock>(stockList);

                var movementList = await _context.StockMovements
                    .Include(m => m.Product)
                    .Include(m => m.Branch)
                    .OrderByDescending(m => m.Date)
                    .Take(50)
                    .ToListAsync();

                RecentMovements = new ObservableCollection<StockMovement>(movementList);

                // Calculate sub-totals by PRODUCT (across all branches)
                var summaries = stockList
                    .GroupBy(s => s.Product!.Description)
                    .Select(g => new StockSummaryItem
                    {
                        ItemName = g.Key,
                        TotalWeight = g.Sum(s => s.CurrentWeight)
                    })
                    .OrderByDescending(s => s.TotalWeight)
                    .ToList();

                ProductSummaries = new ObservableCollection<StockSummaryItem>(summaries);
                TotalStockWeight = summaries.Sum(s => s.TotalWeight);

                Branches = new ObservableCollection<Branch>(await _context.Branches.ToListAsync());
                Products = new ObservableCollection<Product>(await _context.Products.Where(p => p.IsActive).ToListAsync());

                if (SelectedBranch == null)
                {
                    var settings = await _settingsService.GetSystemSettingsAsync();
                    if (settings.DefaultOriginBranchId != null)
                        SelectedBranch = Branches.FirstOrDefault(b => b.Id == settings.DefaultOriginBranchId);

                    if (SelectedBranch == null)
                        SelectedBranch = Branches.FirstOrDefault();
                }

                if (SelectedProduct == null) SelectedProduct = Products.FirstOrDefault();
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task RegisterManualEntry()
        {
            if (SelectedBranch == null || SelectedProduct == null || EntryWeight <= 0)
            {
                System.Windows.MessageBox.Show("Por favor complete todos los datos (Sucursal, Producto y Peso).", "Validación");
                return;
            }

            try
            {
                await _stockService.RegisterMovementAsync(
                    SelectedProduct.Id,
                    SelectedBranch.Id,
                    SelectedMovementType,
                    EntryWeight,
                    "AJUSTE MANUAL",
                    EntryNote,
                    "Admin"
                );

                System.Windows.MessageBox.Show("Stock actualizado correctamente.", "Éxito");

                EntryWeight = 0;
                EntryNote = string.Empty;
                await LoadData();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error al registrar stock: {ex.Message}", "Error");
            }
        }
    }

    public class StockSummaryItem
    {
        public string ItemName { get; set; } = string.Empty;
        public decimal TotalWeight { get; set; }
    }
}
