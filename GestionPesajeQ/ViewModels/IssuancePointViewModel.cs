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
    public partial class IssuancePointViewModel : ObservableObject
    {
        private readonly AppDbContext _context;

        [ObservableProperty]
        private ObservableCollection<IssuancePoint> _issuancePoints = new();

        [ObservableProperty]
        private string _name = string.Empty;

        [ObservableProperty]
        private int _pointNumber;

        [ObservableProperty]
        private string _desktopName = System.Environment.MachineName;

        [ObservableProperty]
        private IssuancePoint? _selectedPoint;

        public IssuancePointViewModel(AppDbContext context)
        {
            _context = context;
            LoadPointsCommand.Execute(null);
        }

        partial void OnSelectedPointChanged(IssuancePoint? value)
        {
            if (value != null)
            {
                Name = value.Name;
                PointNumber = value.Number;
                DesktopName = value.DesktopName ?? string.Empty;
                // We'll also allow editing the last sequence number through a new property if preferred, 
                // but let's keep it simple: if editing, we update the object.
            }
        }

        [RelayCommand]
        private void ClearSelection()
        {
            SelectedPoint = null;
            Name = string.Empty;
            PointNumber = 0;
            DesktopName = System.Environment.MachineName;
        }

        [RelayCommand]
        private async Task LoadPoints()
        {
            IssuancePoints = new ObservableCollection<IssuancePoint>(await _context.IssuancePoints.ToListAsync());
        }

        [RelayCommand]
        private async Task SavePoint()
        {
            if (string.IsNullOrEmpty(Name) || PointNumber <= 0) return;

            // Check for duplicate Point Number
            var duplicate = await _context.IssuancePoints
                .AnyAsync(p => p.Number == PointNumber && (SelectedPoint == null || p.Id != SelectedPoint.Id));

            if (duplicate)
            {
                System.Windows.MessageBox.Show($"Ya existe el Punto de Venta {PointNumber:D4}. Por favor elija otro.", "Error de Duplicidad");
                return;
            }

            if (SelectedPoint == null)
            {
                var point = new IssuancePoint
                {
                    Name = Name,
                    Number = PointNumber,
                    DesktopName = DesktopName,
                    LastShipmentNumber = 0
                };
                _context.IssuancePoints.Add(point);
            }
            else
            {
                SelectedPoint.Name = Name;
                SelectedPoint.Number = PointNumber;
                SelectedPoint.DesktopName = DesktopName;
                _context.IssuancePoints.Update(SelectedPoint);
            }

            await _context.SaveChangesAsync();
            await LoadPoints();
            ClearSelection();
        }

        [RelayCommand]
        private async Task DeletePoint(IssuancePoint point)
        {
            _context.IssuancePoints.Remove(point);
            await _context.SaveChangesAsync();
            await LoadPoints();
        }
    }
}
