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
    public partial class ShipmentControlViewModel : ObservableObject
    {
        private readonly AppDbContext _context;

        [ObservableProperty]
        private ObservableCollection<Shipment> _recentShipments = new();

        [ObservableProperty]
        private Shipment? _selectedShipment;

        public ShipmentControlViewModel(AppDbContext context)
        {
            _context = context;
            LoadShipmentsCommand.Execute(null);
        }

        [ObservableProperty]
        private bool _isBusy;

        [RelayCommand]
        private async Task LoadShipments()
        {
            try
            {
                IsBusy = true;
                var shipments = await _context.Shipments
                    .Include(s => s.OriginBranch)
                    .Include(s => s.DestinationBranch)
                    .Include(s => s.Truck)
                    .Include(s => s.Driver)
                    .Include(s => s.Items)
                        .ThenInclude(i => i.Product)
                    .OrderByDescending(s => s.Date)
                    .Take(50)
                    .ToListAsync();

                RecentShipments = new ObservableCollection<Shipment>(shipments);
            }
            catch (System.Exception ex)
            {
                System.Windows.MessageBox.Show($"Error al cargar remitos: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
