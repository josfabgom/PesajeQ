using GestionPesajeQ.Data;
using GestionPesajeQ.Models;
using System;
using System.Threading.Tasks;

namespace GestionPesajeQ.Services
{
    public interface IAuditService
    {
        Task LogAsync(string action, string module, string details);
    }

    public class AuditService : IAuditService
    {
        private readonly AppDbContext _context;
        private readonly IAuthService _authService;

        public AuditService(AppDbContext context, IAuthService authService)
        {
            _context = context;
            _authService = authService;
        }

        public async Task LogAsync(string action, string module, string details)
        {
            var log = new AuditLog
            {
                Username = _authService.CurrentUser?.Username ?? "System",
                Action = action,
                Module = module,
                Details = details,
                Timestamp = DateTime.Now
            };

            _context.AuditLogs.Add(log);
            await _context.SaveChangesAsync();
        }
    }
}
