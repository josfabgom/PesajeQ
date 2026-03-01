using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using GestionPesajeQ.Data;
using GestionPesajeQ.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;

namespace GestionPesajeQ.Services
{
    public interface ISettingsService
    {
        DbConfig GetDbConfig();
        void SaveDbConfig(DbConfig config);
        string GetConnectionString();
        bool TestConnection(DbConfig config);

        SystemSetting GetSystemSettings();
        Task<SystemSetting> GetSystemSettingsAsync();
        Task SaveSystemSettingsAsync(SystemSetting settings);
    }

    public class DbConfig
    {
        public string Server { get; set; } = "Casa\\SQLEXPRESS";
        public string Database { get; set; } = "PesajeQ";
        public string User { get; set; } = "SA";
        public string Password { get; set; } = "siste01A";
        public bool TrustServerCertificate { get; set; } = true;
    }

    public class SettingsService : ISettingsService
    {
        private readonly string _configPath;
        private readonly IServiceProvider? _serviceProvider;

        public SettingsService(IServiceProvider? serviceProvider)
        {
            _configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "dbconfig.json");
            _serviceProvider = serviceProvider;
        }

        public DbConfig GetDbConfig()
        {
            if (File.Exists(_configPath))
            {
                try
                {
                    string json = File.ReadAllText(_configPath);
                    return JsonSerializer.Deserialize<DbConfig>(json) ?? new DbConfig();
                }
                catch { return new DbConfig(); }
            }
            return new DbConfig();
        }

        public void SaveDbConfig(DbConfig config)
        {
            string json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_configPath, json);
        }

        public string GetConnectionString()
        {
            var config = GetDbConfig();
            return $"Server={config.Server};Database={config.Database};User Id={config.User};Password={config.Password};TrustServerCertificate={config.TrustServerCertificate};";
        }

        public bool TestConnection(DbConfig config)
        {
            string connString = $"Server={config.Server};Database={config.Database};User Id={config.User};Password={config.Password};TrustServerCertificate={config.TrustServerCertificate};timeout=5";
            try
            {
                var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
                optionsBuilder.UseSqlServer(connString);
                using (var context = new AppDbContext(optionsBuilder.Options))
                {
                    return context.Database.CanConnect();
                }
            }
            catch { return false; }
        }

        public SystemSetting GetSystemSettings()
        {
            if (_serviceProvider == null) throw new InvalidOperationException("Service provider not initialized.");
            using (var scope = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.CreateScope(_serviceProvider))
            {
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var settings = context.SystemSettings.FirstOrDefault();
                if (settings == null)
                {
                    settings = new SystemSetting();
                    context.SystemSettings.Add(settings);
                    context.SaveChanges();
                }
                return settings!;
            }
        }

        public async Task<SystemSetting> GetSystemSettingsAsync()
        {
            if (_serviceProvider == null) throw new InvalidOperationException("Service provider not initialized.");
            using (var scope = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.CreateScope(_serviceProvider))
            {
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var settings = await context.SystemSettings.FirstOrDefaultAsync();
                if (settings == null)
                {
                    settings = new SystemSetting();
                    context.SystemSettings.Add(settings);
                    await context.SaveChangesAsync();
                }
                return settings!;
            }
        }

        public async Task SaveSystemSettingsAsync(SystemSetting settings)
        {
            if (_serviceProvider == null) throw new InvalidOperationException("Service provider not initialized.");
            using (var scope = Microsoft.Extensions.DependencyInjection.ServiceProviderServiceExtensions.CreateScope(_serviceProvider))
            {
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var existing = await context.SystemSettings.FirstOrDefaultAsync();
                if (existing == null)
                {
                    context.SystemSettings.Add(settings);
                }
                else
                {
                    existing.CompanyName = settings.CompanyName;
                    existing.Address = settings.Address;
                    existing.Phone = settings.Phone;
                    existing.LogoBase64 = settings.LogoBase64;
                    existing.Email = settings.Email;
                    existing.Website = settings.Website;
                    existing.DefaultOriginBranchId = settings.DefaultOriginBranchId;
                    existing.IsDarkMode = settings.IsDarkMode;
                    context.SystemSettings.Update(existing);
                }
                await context.SaveChangesAsync();
            }
        }
    }
}
