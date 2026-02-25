using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GestionPesajeQ.Data;
using GestionPesajeQ.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace GestionPesajeQ.ViewModels
{
    public partial class LogisticsViewModel : ObservableObject
    {
        private readonly AppDbContext _context;

        [ObservableProperty]
        private ObservableCollection<Truck> _trucks = new();

        [ObservableProperty]
        private ObservableCollection<Driver> _drivers = new();

        [ObservableProperty]
        private Truck? _selectedTruck;

        [ObservableProperty]
        private Driver? _selectedDriver;

        // Truck Form
        [ObservableProperty]
        private string _licensePlate = string.Empty;
        [ObservableProperty]
        private string _truckBrand = string.Empty;
        [ObservableProperty]
        private decimal _defaultTara;

        // Driver Form
        [ObservableProperty]
        private string _driverName = string.Empty;
        [ObservableProperty]
        private string _driverDni = string.Empty;

        public LogisticsViewModel(AppDbContext context)
        {
            _context = context;
            LoadDataCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadData()
        {
            Trucks = new ObservableCollection<Truck>(await _context.Trucks.ToListAsync());
            Drivers = new ObservableCollection<Driver>(await _context.Drivers.ToListAsync());
        }

        [RelayCommand]
        private async Task SaveTruck()
        {
            if (string.IsNullOrEmpty(LicensePlate)) return;
            var truck = new Truck { LicensePlate = LicensePlate, Brand = TruckBrand, DefaultTara = DefaultTara };
            _context.Trucks.Add(truck);
            await _context.SaveChangesAsync();
            await LoadData();
            LicensePlate = string.Empty;
            TruckBrand = string.Empty;
            DefaultTara = 0;
        }

        [RelayCommand]
        private async Task SaveDriver()
        {
            if (string.IsNullOrEmpty(DriverName)) return;
            var driver = new Driver { FullName = DriverName, Dni = DriverDni };
            _context.Drivers.Add(driver);
            await _context.SaveChangesAsync();
            await LoadData();
            DriverName = string.Empty;
            DriverDni = string.Empty;
        }
    }
}
