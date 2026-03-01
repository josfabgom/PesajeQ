using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GestionPesajeQ.Data;
using GestionPesajeQ.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace GestionPesajeQ.ViewModels
{
    public partial class CategoryViewModel : ObservableObject
    {
        private readonly AppDbContext _context;

        [ObservableProperty]
        private ObservableCollection<Category> _categories = new();

        [ObservableProperty]
        private Category? _selectedCategory;

        [ObservableProperty]
        private string _name = string.Empty;

        [ObservableProperty]
        private string _description = string.Empty;

        [ObservableProperty]
        private bool _isEditing;

        public CategoryViewModel(AppDbContext context)
        {
            _context = context;
            LoadCategoriesCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadCategories()
        {
            var list = await _context.Categories.ToListAsync();
            Categories = new ObservableCollection<Category>(list);
        }

        [RelayCommand]
        private async Task SaveCategory()
        {
            if (string.IsNullOrWhiteSpace(Name)) return;

            if (IsEditing && SelectedCategory != null)
            {
                SelectedCategory.Name = Name;
                SelectedCategory.Description = Description;
                _context.Categories.Update(SelectedCategory);
            }
            else
            {
                var newCat = new Category { Name = Name, Description = Description };
                _context.Categories.Add(newCat);
            }

            await _context.SaveChangesAsync();
            await LoadCategories();
            ClearForm();
        }

        [RelayCommand]
        private void EditCategory(Category? cat)
        {
            if (cat == null) return;
            SelectedCategory = cat;
            Name = cat.Name;
            Description = cat.Description ?? string.Empty;
            IsEditing = true;
        }

        [RelayCommand]
        private async Task DeleteCategory(Category? cat)
        {
            if (cat == null) return;

            // Integrity Check: Are there products in this category?
            bool hasProducts = await _context.Products.AnyAsync(p => p.CategoryId == cat.Id);

            if (hasProducts)
            {
                System.Windows.MessageBox.Show(
                    "No se puede eliminar la categoría porque tiene productos asociados.\n\nPrimero debe reasignar o eliminar los productos de esta categoría.",
                    "Restricción de Integridad",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Warning);
                return;
            }

            var confirm = System.Windows.MessageBox.Show(
                $"¿Está seguro de eliminar la categoría '{cat.Name}'?",
                "Confirmar Eliminación",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Question);

            if (confirm == System.Windows.MessageBoxResult.Yes)
            {
                _context.Categories.Remove(cat);
                await _context.SaveChangesAsync();
                await LoadCategories();
            }
        }

        [RelayCommand]
        private void ClearForm()
        {
            Name = string.Empty;
            Description = string.Empty;
            SelectedCategory = null;
            IsEditing = false;
        }
    }
}
