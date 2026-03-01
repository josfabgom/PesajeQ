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
    public partial class ProductViewModel : ObservableObject
    {
        private readonly AppDbContext _context;

        [ObservableProperty]
        private ObservableCollection<Product> _products = new();

        [ObservableProperty]
        private Product? _selectedProduct;

        [ObservableProperty]
        private ObservableCollection<Category> _categories = new();

        // Form Fields
        [ObservableProperty]
        private string _code = string.Empty;

        [ObservableProperty]
        private string _description = string.Empty;

        [ObservableProperty]
        private decimal _unitPrice;

        [ObservableProperty]
        private Category? _selectedCategory;

        [ObservableProperty]
        private bool _isEditing;

        [ObservableProperty]
        private bool _isActive = true;

        public ProductViewModel(AppDbContext context)
        {
            _context = context;
            LoadProductsCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadProducts()
        {
            Products = new ObservableCollection<Product>(await _context.Products.Include(p => p.Category).ToListAsync());
            Categories = new ObservableCollection<Category>(await _context.Categories.Where(c => c.IsActive).ToListAsync());
        }

        [RelayCommand]
        private async Task SaveProduct()
        {
            if (string.IsNullOrWhiteSpace(Code) || string.IsNullOrWhiteSpace(Description))
                return;

            if (IsEditing && SelectedProduct != null)
            {
                SelectedProduct.Code = Code;
                SelectedProduct.Description = Description;
                SelectedProduct.UnitPrice = UnitPrice;
                SelectedProduct.CategoryId = SelectedCategory?.Id;
                SelectedProduct.IsActive = IsActive;
                _context.Products.Update(SelectedProduct);
            }
            else
            {
                var newProduct = new Product
                {
                    Code = Code,
                    Description = Description,
                    UnitPrice = UnitPrice,
                    CategoryId = SelectedCategory?.Id,
                    IsActive = IsActive,
                    CreatedAt = DateTime.Now
                };
                _context.Products.Add(newProduct);
            }

            await _context.SaveChangesAsync();
            await LoadProducts();
            ClearForm();
        }

        [RelayCommand]
        private void EditProduct(Product? product)
        {
            if (product == null) return;

            SelectedProduct = product;
            Code = product.Code;
            Description = product.Description;
            UnitPrice = product.UnitPrice;
            SelectedCategory = Categories.FirstOrDefault(c => c.Id == product.CategoryId);
            IsActive = product.IsActive;
            IsEditing = true;
        }

        [RelayCommand]
        private async Task DeleteProduct(Product? product)
        {
            if (product == null) return;

            // Check for associations manually to give a better message
            bool hasItems = await _context.ShipmentItems.AnyAsync(i => i.ProductId == product.Id);
            bool hasStock = await _context.Stocks.AnyAsync(s => s.ProductId == product.Id);
            bool hasMovements = await _context.StockMovements.AnyAsync(m => m.ProductId == product.Id);

            if (hasItems || hasStock || hasMovements)
            {
                var result = System.Windows.MessageBox.Show(
                    "Este producto tiene movimientos o remitos asociados y NO puede ser eliminado por integridad referencial.\n\n¿Desea marcarlo como INACTIVO para que no aparezca en nuevas operaciones?",
                    "Restricción de Integridad",
                    System.Windows.MessageBoxButton.YesNo,
                    System.Windows.MessageBoxImage.Warning);

                if (result == System.Windows.MessageBoxResult.Yes)
                {
                    product.IsActive = false;
                    _context.Products.Update(product);
                    await _context.SaveChangesAsync();
                    await LoadProducts();
                }
                return;
            }

            var confirm = System.Windows.MessageBox.Show($"¿Está seguro de eliminar permanentemente el producto {product.Description}?", "Confirmar Eliminación", System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Question);
            if (confirm == System.Windows.MessageBoxResult.Yes)
            {
                try
                {
                    _context.Products.Remove(product);
                    await _context.SaveChangesAsync();
                    await LoadProducts();
                }
                catch (Exception ex)
                {
                    System.Windows.MessageBox.Show($"Error al eliminar: {ex.Message}", "Error");
                }
            }
        }

        [RelayCommand]
        private void ClearForm()
        {
            Code = string.Empty;
            Description = string.Empty;
            UnitPrice = 0;
            SelectedCategory = null;
            SelectedProduct = null;
            IsActive = true;
            IsEditing = false;
        }
    }
}
