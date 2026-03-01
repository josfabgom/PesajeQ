using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GestionPesajeQ.Data;
using GestionPesajeQ.Models;
using GestionPesajeQ.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace GestionPesajeQ.ViewModels
{
    public partial class SettingsViewModel : ObservableObject
    {
        private readonly ISettingsService _settingsService;

        [ObservableProperty]
        private string _server = string.Empty;

        [ObservableProperty]
        private string _database = string.Empty;

        [ObservableProperty]
        private string _user = string.Empty;

        [ObservableProperty]
        private string _password = string.Empty;

        [ObservableProperty]
        private bool _trustServerCertificate;

        [ObservableProperty]
        private string _companyName = string.Empty;

        [ObservableProperty]
        private string _address = string.Empty;

        [ObservableProperty]
        private string _phone = string.Empty;

        [ObservableProperty]
        private string _email = string.Empty;

        [ObservableProperty]
        private string _website = string.Empty;

        [ObservableProperty]
        private string? _logoBase64;

        [ObservableProperty]
        private bool _isBusy;

        [ObservableProperty]
        private ObservableCollection<Branch> _branches = new();

        [ObservableProperty]
        private Branch? _selectedDefaultBranch;

        [ObservableProperty]
        private bool _isDarkMode;

        private readonly AppDbContext _context;

        public SettingsViewModel(ISettingsService settingsService, AppDbContext context)
        {
            _settingsService = settingsService;
            _context = context;
            LoadSettings();
        }

        private async void LoadSettings()
        {
            var db = _settingsService.GetDbConfig();
            Server = db.Server;
            Database = db.Database;
            User = db.User;
            Password = db.Password;
            TrustServerCertificate = db.TrustServerCertificate;

            try
            {
                var system = await _settingsService.GetSystemSettingsAsync();
                CompanyName = system.CompanyName;
                Address = system.Address;
                Phone = system.Phone;
                Email = system.Email ?? string.Empty;
                Website = system.Website ?? string.Empty;
                LogoBase64 = system.LogoBase64;
                IsDarkMode = system.IsDarkMode;

                // Load branches
                var branchList = await _context.Branches.ToListAsync();
                Branches = new ObservableCollection<Branch>(branchList);
                SelectedDefaultBranch = Branches.FirstOrDefault(b => b.Id == system.DefaultOriginBranchId);
            }
            catch { /* DB may not be reachable yet */ }
        }

        [RelayCommand]
        private void TestDbConnection()
        {
            var config = new DbConfig
            {
                Server = Server,
                Database = Database,
                User = User,
                Password = Password,
                TrustServerCertificate = TrustServerCertificate
            };

            if (_settingsService.TestConnection(config))
                MessageBox.Show("Conexión exitosa.", "Prueba de Conexión", MessageBoxButton.OK, MessageBoxImage.Information);
            else
                MessageBox.Show("No se pudo conectar a la base de datos con estos parámetros.", "Error de Conexión", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        [RelayCommand]
        private void SaveDbConfig()
        {
            var config = new DbConfig
            {
                Server = Server,
                Database = Database,
                User = User,
                Password = Password,
                TrustServerCertificate = TrustServerCertificate
            };

            _settingsService.SaveDbConfig(config);
            MessageBox.Show("Configuración de base de datos guardada. Reinicie la aplicación para aplicar los cambios.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        [RelayCommand]
        private async Task SaveSystemSettings()
        {
            IsBusy = true;
            try
            {
                var settings = new SystemSetting
                {
                    CompanyName = CompanyName,
                    Address = Address,
                    Phone = Phone,
                    Email = Email,
                    Website = Website,
                    LogoBase64 = LogoBase64,
                    DefaultOriginBranchId = SelectedDefaultBranch?.Id,
                    IsDarkMode = IsDarkMode
                };

                await _settingsService.SaveSystemSettingsAsync(settings);
                App.ChangeTheme(IsDarkMode);
                MessageBox.Show("Configuración del sistema guardada con éxito.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar en BD: {ex.Message}", "Error");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private void SelectLogo()
        {
            var openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image files (*.png;*.jpeg;*.jpg)|*.png;*.jpeg;*.jpg";
            if (openFileDialog.ShowDialog() == true)
            {
                byte[] imageArray = File.ReadAllBytes(openFileDialog.FileName);
                LogoBase64 = Convert.ToBase64String(imageArray);
            }
        }
    }
}
