using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GestionPesajeQ.Data;
using GestionPesajeQ.Models;
using GestionPesajeQ.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace GestionPesajeQ.ViewModels
{
    public partial class ReportsViewModel : ObservableObject
    {
        private readonly AppDbContext _context;
        private readonly IMaintenanceService _maintenanceService;
        private readonly IAuditService _auditService;

        [ObservableProperty]
        private ObservableCollection<AuditLog> _recentLogs = new();

        [ObservableProperty]
        private bool _isBusy;

        public ReportsViewModel(AppDbContext context, IMaintenanceService maintenanceService, IAuditService auditService)
        {
            _context = context;
            _maintenanceService = maintenanceService;
            _auditService = auditService;
            LoadLogsCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadLogs()
        {
            var logs = await _context.AuditLogs
                .OrderByDescending(l => l.Timestamp)
                .Take(100)
                .ToListAsync();
            RecentLogs = new ObservableCollection<AuditLog>(logs);
        }

        [RelayCommand]
        private async Task CreateBackup()
        {
            try
            {
                IsBusy = true;
                // For demo, using a default path or Desktop
                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string result = await _maintenanceService.CreateBackupAsync(desktopPath);

                await _auditService.LogAsync("Generación de Backup", "Mantenimiento", $"Backup creado en: {result}");
                MessageBox.Show($"Copia de seguridad creada con éxito en:\n{result}", "Mantenimiento");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al crear backup: {ex.Message}", "Error");
            }
            finally
            {
                IsBusy = false;
                await LoadLogs();
            }
        }
    }
}
