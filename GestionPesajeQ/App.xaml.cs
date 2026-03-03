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

        public static void ChangeTheme(bool isDark)
        {
            var app = (App)Application.Current;
            var themeName = isDark ? "DarkTheme.xaml" : "LightTheme.xaml";
            var uri = new Uri($"pack://application:,,,/Themes/{themeName}", UriKind.Absolute);

            ResourceDictionary theme = new ResourceDictionary { Source = uri };

            app.Resources.MergedDictionaries.Clear();
            app.Resources.MergedDictionaries.Add(theme);
        }

        public App()
        {
            ServiceCollection services = new ServiceCollection();
            ConfigureServices(services);
            ServiceProvider = services.BuildServiceProvider();
        }

        private void ConfigureServices(ServiceCollection services)
        {
            // Configuration Service
            services.AddSingleton<ISettingsService, SettingsService>();

            // Bootstrap connection string
            var tempSettings = new SettingsService(null);
            string connString = tempSettings.GetConnectionString();

            // Database context
            services.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(connString));

            // Services
            services.AddSingleton<IScaleService, MockScaleService>();
            services.AddSingleton<IPrintService, TicketPrintService>();
            services.AddSingleton<IAuthService, AuthService>();
            services.AddSingleton<IAuditService, AuditService>();
            services.AddSingleton<IMaintenanceService, MaintenanceService>();
            services.AddSingleton<IStockService, StockService>();

            // ViewModels
            services.AddSingleton<MainViewModel>();
            services.AddTransient<LoginViewModel>();
            services.AddTransient<UserViewModel>();
            services.AddTransient<ProductViewModel>();
            services.AddTransient<CategoryViewModel>();
            services.AddTransient<ShipmentViewModel>();
            services.AddTransient<LogisticsViewModel>();
            services.AddTransient<PrePackingViewModel>();
            services.AddTransient<BranchViewModel>();
            services.AddTransient<ReportsViewModel>();
            services.AddTransient<IssuancePointViewModel>();
            services.AddTransient<ShipmentControlViewModel>();
            services.AddTransient<DeliveryViewModel>();
            services.AddTransient<StockViewModel>();
            services.AddTransient<SettingsViewModel>();
            services.AddTransient<HardwareViewModel>();
            services.AddTransient<PrinterSettingsViewModel>();

            // Main Window
            services.AddSingleton<MainWindow>();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            try
            {
                base.OnStartup(e);

                // Migrate and Seed
                using (var scope = ServiceProvider.CreateScope())
                {
                    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    var auth = scope.ServiceProvider.GetRequiredService<IAuthService>();

                    context.Database.Migrate();

                    // Load and Apply Theme
                    var settingsService = scope.ServiceProvider.GetRequiredService<ISettingsService>();
                    var settings = settingsService.GetSystemSettings();
                    ChangeTheme(settings.IsDarkMode);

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

                    // Auto-configure Hardware for current machine
                    var machineName = Environment.MachineName;
                    var workstation = context.PuestosPC
                        .Include(w => w.Balanza)
                        .Include(w => w.IssuancePoint)
                        .FirstOrDefault(w => w.MachineName == machineName);

                    if (workstation != null)
                    {
                        var scaleService = scope.ServiceProvider.GetRequiredService<IScaleService>();
                        if (workstation.Balanza != null)
                        {
                            scaleService.PortName = workstation.Balanza.PortName;
                        }

                        // Store IssuancePoint for later use if needed (e.g. in a SessionService)
                        // This helps the system know which serial number to use.
                    }
                }

                var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
                mainWindow.Show();
            }
            catch (Exception ex)
            {
                System.IO.File.WriteAllText("startup_error.log", ex.ToString());
                MessageBox.Show("Error de inicio: " + ex.Message);
            }
        }
    }
}
