using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using Microsoft.Extensions.DependencyInjection;
using GestionPesajeQ.Services;
using GestionPesajeQ.Models;

namespace GestionPesajeQ.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IAuthService _authService;
        private readonly ISettingsService _settingsService;

        [ObservableProperty]
        private string _title = "Gestion de Pesaje Q - Inicio de Sesión";

        [ObservableProperty]
        private object? _currentView;

        [ObservableProperty]
        private bool _isLoggedIn;

        [ObservableProperty]
        private User? _currentUser;

        [ObservableProperty]
        private string _companyName = "Gestion Pesaje Q";

        [ObservableProperty]
        private string? _logoBase64;

        public MainViewModel(IServiceProvider serviceProvider, IAuthService authService, ISettingsService settingsService)
        {
            _serviceProvider = serviceProvider;
            _authService = authService;
            _settingsService = settingsService;
            LoadSettings();
            ShowLogin();
        }

        private async void LoadSettings()
        {
            try
            {
                var settings = await _settingsService.GetSystemSettingsAsync();
                CompanyName = settings.CompanyName;
                LogoBase64 = settings.LogoBase64;
            }
            catch { /* DB might be down */ }
        }

        [RelayCommand]
        private void ShowLogin()
        {
            var loginVm = _serviceProvider.GetRequiredService<LoginViewModel>();
            loginVm.OnLoginSuccess += () =>
            {
                IsLoggedIn = true;
                CurrentUser = _authService.CurrentUser;
                Title = "Gestion de Pesaje Q - Dashboard";
                ShowShipment(); // Default landing page
            };
            CurrentView = loginVm;
            IsLoggedIn = false;
        }

        [RelayCommand]
        private void Logout()
        {
            _authService.Logout();
            IsLoggedIn = false;
            CurrentUser = null;
            ShowLogin();
        }

        [RelayCommand]
        private void ShowProducts()
        {
            if (!IsLoggedIn) return;
            CurrentView = _serviceProvider.GetRequiredService<ProductViewModel>();
            Title = "Gestion de Productos";
        }

        [RelayCommand]
        private void ShowCategories()
        {
            if (!IsLoggedIn) return;
            CurrentView = _serviceProvider.GetRequiredService<CategoryViewModel>();
            Title = "Gestión de Categorías";
        }

        [RelayCommand]
        private void ShowShipment()
        {
            if (!IsLoggedIn) return;
            CurrentView = _serviceProvider.GetRequiredService<ShipmentViewModel>();
            Title = "Armado de Remito";
        }

        [RelayCommand]
        private void ShowLogistics()
        {
            if (!IsLoggedIn) return;
            CurrentView = _serviceProvider.GetRequiredService<LogisticsViewModel>();
            Title = "Gestion de Logistica";
        }

        [RelayCommand]
        private void ShowPrePacking()
        {
            if (!IsLoggedIn) return;
            CurrentView = _serviceProvider.GetRequiredService<PrePackingViewModel>();
            Title = "Pre-Empaque";
        }

        [RelayCommand]
        private void ShowBranches()
        {
            if (!IsLoggedIn || _authService.CurrentUser?.Role < UserRole.Manager) return;
            CurrentView = _serviceProvider.GetRequiredService<BranchViewModel>();
            Title = "Gestión de Sucursales";
        }

        [RelayCommand]
        private void ShowReports()
        {
            if (!IsLoggedIn || _authService.CurrentUser?.Role < UserRole.Manager) return;
            CurrentView = _serviceProvider.GetRequiredService<ReportsViewModel>();
            Title = "Reportes y Estadísticas";
        }

        [RelayCommand]
        private void ShowIssuancePoints()
        {
            if (!IsLoggedIn || _authService.CurrentUser?.Role < UserRole.Administrator) return;
            CurrentView = _serviceProvider.GetRequiredService<IssuancePointViewModel>();
            Title = "Puntos de Emisión";
        }

        [RelayCommand]
        private void ShowUsers()
        {
            if (!IsLoggedIn || _authService.CurrentUser?.Role < UserRole.Administrator) return;
            CurrentView = _serviceProvider.GetRequiredService<UserViewModel>();
            Title = "Gestión de Usuarios";
        }

        [RelayCommand]
        private void ShowSettings()
        {
            if (!IsLoggedIn || _authService.CurrentUser?.Role < UserRole.Administrator) return;
            CurrentView = _serviceProvider.GetRequiredService<SettingsViewModel>();
            Title = "Configuración del Sistema";
        }

        [RelayCommand]
        private void ShowShipmentControl()
        {
            if (!IsLoggedIn) return;
            CurrentView = _serviceProvider.GetRequiredService<ShipmentControlViewModel>();
            Title = "Control de Remitos Generados";
        }

        [RelayCommand]
        private void ShowDeliveryControl()
        {
            if (!IsLoggedIn) return;
            CurrentView = _serviceProvider.GetRequiredService<DeliveryViewModel>();
            Title = "Gestión de Entregas y Despacho";
        }

        [RelayCommand]
        private void ShowStock()
        {
            if (!IsLoggedIn) return;
            CurrentView = _serviceProvider.GetRequiredService<StockViewModel>();
            Title = "Control de Stock e Inventario";
        }

        [RelayCommand]
        private void ShowHardware()
        {
            if (!IsLoggedIn || _authService.CurrentUser?.Role < UserRole.Administrator) return;
            CurrentView = _serviceProvider.GetRequiredService<HardwareViewModel>();
            Title = "Gestión de Hardware";
        }

        [RelayCommand]
        private void ShowPrinterSettings()
        {
            if (!IsLoggedIn || _authService.CurrentUser?.Role < UserRole.Administrator) return;
            CurrentView = _serviceProvider.GetRequiredService<PrinterSettingsViewModel>();
            Title = "Configuración de Etiquetas Zebra";
        }
    }
}
