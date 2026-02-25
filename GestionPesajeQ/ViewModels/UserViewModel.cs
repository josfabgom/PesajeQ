using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GestionPesajeQ.Data;
using GestionPesajeQ.Models;
using GestionPesajeQ.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace GestionPesajeQ.ViewModels
{
    public partial class UserViewModel : ObservableObject
    {
        private readonly AppDbContext _context;
        private readonly IAuthService _authService;

        [ObservableProperty]
        private ObservableCollection<User> _users = new();

        [ObservableProperty]
        private string _username = string.Empty;

        [ObservableProperty]
        private string _fullName = string.Empty;

        [ObservableProperty]
        private string _password = string.Empty;

        [ObservableProperty]
        private UserRole _selectedRole = UserRole.Operator;

        [ObservableProperty]
        private User? _selectedUser;

        public Array Roles => Enum.GetValues(typeof(UserRole));

        public UserViewModel(AppDbContext context, IAuthService authService)
        {
            _context = context;
            _authService = authService;
            LoadUsersCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadUsers()
        {
            Users = new ObservableCollection<User>(await _context.Users.ToListAsync());
        }

        [RelayCommand]
        private async Task SaveUser()
        {
            if (string.IsNullOrEmpty(Username) || (SelectedUser == null && string.IsNullOrEmpty(Password))) return;

            if (SelectedUser == null)
            {
                var user = new User
                {
                    Username = Username,
                    FullName = FullName,
                    PasswordHash = _authService.HashPassword(Password),
                    Role = SelectedRole,
                    IsActive = true
                };
                _context.Users.Add(user);
            }
            else
            {
                SelectedUser.Username = Username;
                SelectedUser.FullName = FullName;
                SelectedUser.Role = SelectedRole;
                if (!string.IsNullOrEmpty(Password))
                {
                    SelectedUser.PasswordHash = _authService.HashPassword(Password);
                }
                _context.Users.Update(SelectedUser);
            }

            await _context.SaveChangesAsync();
            await LoadUsers();
            ClearFields();
        }

        [RelayCommand]
        private void ClearFields()
        {
            Username = string.Empty;
            FullName = string.Empty;
            Password = string.Empty;
            SelectedRole = UserRole.Operator;
            SelectedUser = null;
        }

        partial void OnSelectedUserChanged(User? value)
        {
            if (value != null)
            {
                Username = value.Username;
                FullName = value.FullName;
                SelectedRole = value.Role;
                Password = ""; // Clear password field for security
            }
        }
    }
}
