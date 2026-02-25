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

        // Form Fields
        [ObservableProperty]
        private string _code = string.Empty;

        [ObservableProperty]
        private string _description = string.Empty;

        [ObservableProperty]
        private decimal _unitPrice;

        [ObservableProperty]
        private string? _category;

        [ObservableProperty]
        private bool _isEditing;

        public ProductViewModel(AppDbContext context)
        {
            _context = context;
            LoadProductsCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadProducts()
        {
            var productList = await _context.Products.ToListAsync();
            Products = new ObservableCollection<Product>(productList);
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
                SelectedProduct.Category = Category;
                _context.Products.Update(SelectedProduct);
            }
            else
            {
                var newProduct = new Product
                {
                    Code = Code,
                    Description = Description,
                    UnitPrice = UnitPrice,
                    Category = Category,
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
            Category = product.Category;
            IsEditing = true;
        }

        [RelayCommand]
        private async Task DeleteProduct(Product? product)
        {
            if (product == null) return;

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            await LoadProducts();
        }

        [RelayCommand]
        private void ClearForm()
        {
            Code = string.Empty;
            Description = string.Empty;
            UnitPrice = 0;
            Category = string.Empty;
            SelectedProduct = null;
            IsEditing = false;
        }
    }
}
