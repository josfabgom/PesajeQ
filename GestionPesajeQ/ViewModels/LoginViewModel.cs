using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GestionPesajeQ.Services;
using System.Threading.Tasks;

namespace GestionPesajeQ.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly IAuthService _authService;
        private readonly IAuditService _auditService;

        public delegate void LoginSuccessHandler();
        public event LoginSuccessHandler? OnLoginSuccess;

        [ObservableProperty]
        private string _username = string.Empty;

        [ObservableProperty]
        private string _password = string.Empty;

        [ObservableProperty]
        private string _errorMessage = string.Empty;

        [ObservableProperty]
        private bool _isBusy;

        [ObservableProperty]
        private bool _isPasswordVisible;

        public LoginViewModel(IAuthService authService, IAuditService auditService)
        {
            _authService = authService;
            _auditService = auditService;
        }

        [RelayCommand]
        private async Task Login()
        {
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
            {
                ErrorMessage = "Complete todos los campos";
                return;
            }

            IsBusy = true;
            ErrorMessage = string.Empty;

            bool success = await _authService.LoginAsync(Username, Password);

            IsBusy = false;

            if (success)
            {
                await _auditService.LogAsync("Login Exitoso", "Seguridad", $"Usuario {Username} inició sesión");
                OnLoginSuccess?.Invoke();
            }
            else
            {
                await _auditService.LogAsync("Intento Login Fallido", "Seguridad", $"Intento de inicio sesión para usuario: {Username}");
                ErrorMessage = "Usuario o contraseña incorrectos";
            }
        }
    }
}
