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

        [ObservableProperty]
        private string _title = "Gestion de Pesaje Q - Inicio de Sesión";

        [ObservableProperty]
        private object? _currentView;

        [ObservableProperty]
        private bool _isLoggedIn;

        [ObservableProperty]
        private User? _currentUser;

        public MainViewModel(IServiceProvider serviceProvider, IAuthService authService)
        {
            _serviceProvider = serviceProvider;
            _authService = authService;
            ShowLogin();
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
    }
}
