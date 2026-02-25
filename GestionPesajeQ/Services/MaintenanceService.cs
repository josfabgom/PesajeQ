using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using GestionPesajeQ.Data;
using System;
using System.IO;
using System.Threading.Tasks;

namespace GestionPesajeQ.Services
{
    public interface IMaintenanceService
    {
        Task<string> CreateBackupAsync(string targetPath);
    }

    public class MaintenanceService : IMaintenanceService
    {
        private readonly AppDbContext _context;

        public MaintenanceService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<string> CreateBackupAsync(string targetPath)
        {
            try
            {
                var connectionString = _context.Database.GetDbConnection().ConnectionString;
                var dbName = "GestionPesajeQDb"; // Assuming fixed name for now or parse from connection string

                var fileName = $"Backup_GestionPesajeQ_{DateTime.Now:yyyyMMdd_HHmmss}.bak";
                var fullPath = Path.Combine(targetPath, fileName);

                var query = $@"BACKUP DATABASE [{dbName}] TO DISK = '{fullPath}' WITH FORMAT, MEDIANAME = 'SQLServerBackups', NAME = 'Full Backup of {dbName}';";

                await _context.Database.ExecuteSqlRawAsync(query);

                return fullPath;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al crear backup: {ex.Message}");
            }
        }
    }
}
