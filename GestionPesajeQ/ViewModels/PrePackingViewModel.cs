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
    public partial class PrePackingViewModel : ObservableObject
    {
        private readonly AppDbContext _context;
        private readonly IScaleService _scaleService;
        private readonly IPrintService _printService;

        [ObservableProperty]
        private ObservableCollection<Product> _products = new();

        [ObservableProperty]
        private ObservableCollection<PrePackedItem> _recentItems = new();

        [ObservableProperty]
        private Product? _selectedProduct;

        [ObservableProperty]
        private decimal _currentWeight;

        [ObservableProperty]
        private bool _isScaleBusy;

        [ObservableProperty]
        private string _lastGeneratedBarcode = string.Empty;

        [ObservableProperty]
        private bool _hasRecentBarcode;

        public PrePackingViewModel(AppDbContext context, IScaleService scaleService, IPrintService printService)
        {
            _context = context;
            _scaleService = scaleService;
            _printService = printService;
            LoadProductsCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadProducts()
        {
            Products = new ObservableCollection<Product>(await _context.Products.Where(p => p.IsActive).ToListAsync());
            await LoadRecentItems();
        }

        private async Task LoadRecentItems()
        {
            var items = await _context.PrePackedItems
                .Include(i => i.Product)
                .OrderByDescending(i => i.PackedAt)
                .Take(10)
                .ToListAsync();
            RecentItems = new ObservableCollection<PrePackedItem>(items);
        }

        [RelayCommand]
        private async Task ReadWeight()
        {
            IsScaleBusy = true;
            try
            {
                CurrentWeight = await _scaleService.GetCurrentWeightAsync();
            }
            finally
            {
                IsScaleBusy = false;
            }
        }

        [RelayCommand]
        private async Task PackItem()
        {
            if (SelectedProduct == null || CurrentWeight <= 0) return;

            string barcode = $"PKG-{DateTime.Now:yyyyMMdd}-{new Random().Next(1000, 9999)}";

            var newItem = new PrePackedItem
            {
                ProductId = SelectedProduct.Id,
                Weight = CurrentWeight,
                Barcode = barcode,
                PackedAt = DateTime.Now
            };

            _context.PrePackedItems.Add(newItem);
            await _context.SaveChangesAsync();

            LastGeneratedBarcode = barcode;
            HasRecentBarcode = true;
            await LoadRecentItems();

            // Print label
            await _printService.PrintPrePackedLabelAsync(newItem);
        }
    }
}
