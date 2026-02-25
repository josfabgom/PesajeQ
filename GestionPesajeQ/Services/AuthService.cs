using GestionPesajeQ.Models;
using System.Security.Cryptography;
using System.Text;
using System.Linq;
using GestionPesajeQ.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace GestionPesajeQ.Services
{
    public interface IAuthService
    {
        User? CurrentUser { get; }
        Task<bool> LoginAsync(string username, string password);
        void Logout();
        string HashPassword(string password);
        bool IsInRole(UserRole role);
    }

    public class AuthService : IAuthService
    {
        private readonly AppDbContext _context;
        public User? CurrentUser { get; private set; }

        public AuthService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> LoginAsync(string username, string password)
        {
            string hashedInput = HashPassword(password);

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username && u.PasswordHash == hashedInput && u.IsActive);

            if (user != null)
            {
                CurrentUser = user;
                return true;
            }
            return false;
        }

        public void Logout()
        {
            CurrentUser = null;
        }

        public string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha256.ComputeHash(bytes);
                return System.Convert.ToBase64String(hash);
            }
        }

        public bool IsInRole(UserRole role)
        {
            if (CurrentUser == null) return false;
            return CurrentUser.Role >= role; // Hierarchical roles
        }
    }
}
