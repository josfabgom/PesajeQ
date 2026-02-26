using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using GestionPesajeQ.Data;
using GestionPesajeQ.ViewModels;
using GestionPesajeQ.Services;
using GestionPesajeQ.Models;
using System;
using System.Linq;

namespace GestionPesajeQ
{
    public partial class App : Application
    {
        public IServiceProvider ServiceProvider { get; private set; }

        public App()
        {
            ServiceCollection services = new ServiceCollection();
            ConfigureServices(services);
            ServiceProvider = services.BuildServiceProvider();
        }

        private void ConfigureServices(ServiceCollection services)
        {
            // Database context
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer("Server=Casa\\SQLEXPRESS;Database=PesajeQ;User Id=SA;Password=siste01A;TrustServerCertificate=True;"));

            // Services
            services.AddSingleton<IScaleService, MockScaleService>();
            services.AddSingleton<IPrintService, TicketPrintService>();
            services.AddSingleton<IAuthService, AuthService>();
            services.AddSingleton<IAuditService, AuditService>();
            services.AddSingleton<IMaintenanceService, MaintenanceService>();

            // ViewModels
            services.AddSingleton<MainViewModel>();
            services.AddTransient<LoginViewModel>();
            services.AddTransient<UserViewModel>();
            services.AddTransient<ProductViewModel>();
            services.AddTransient<ShipmentViewModel>();
            services.AddTransient<LogisticsViewModel>();
            services.AddTransient<PrePackingViewModel>();
            services.AddTransient<BranchViewModel>();
            services.AddTransient<ReportsViewModel>();
            services.AddTransient<IssuancePointViewModel>();
            services.AddTransient<ShipmentControlViewModel>();
            services.AddTransient<DeliveryViewModel>();

            // Main Window
            services.AddSingleton<MainWindow>();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Migrate and Seed
            using (var scope = ServiceProvider.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var auth = scope.ServiceProvider.GetRequiredService<IAuthService>();

                context.Database.Migrate();

                if (!context.Users.Any())
                {
                    var admin = new User
                    {
                        Username = "admin",
                        FullName = "Administrador del Sistema",
                        PasswordHash = auth.HashPassword("admin123"),
                        Role = UserRole.Administrator,
                        IsActive = true,
                        CanEditConfiguration = true,
                        CanViewReports = true,
                        CanDeleteRecords = true
                    };
                    context.Users.Add(admin);
                    context.SaveChanges();
                }
            }

            var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
    }
}
