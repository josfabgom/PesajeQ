using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GestionPesajeQ.Data;
using GestionPesajeQ.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace GestionPesajeQ.ViewModels
{
    public partial class HardwareViewModel : ObservableObject
    {
        private readonly AppDbContext _context;

        public HardwareViewModel(AppDbContext context)
        {
            _context = context;
            LoadDataCommand = new AsyncRelayCommand(LoadDataAsync);
            SaveScaleCommand = new AsyncRelayCommand(SaveScaleAsync);
            DeleteScaleCommand = new AsyncRelayCommand<Balanza>(DeleteScaleAsync);
            SaveWorkstationCommand = new AsyncRelayCommand(SaveWorkstationAsync);
            DeleteWorkstationCommand = new AsyncRelayCommand<PuestoPC>(DeleteWorkstationAsync);

            _ = LoadDataAsync();
        }

        [ObservableProperty]
        private ObservableCollection<Balanza> _balanzas = new();

        [ObservableProperty]
        private ObservableCollection<PuestoPC> _puestosPC = new();

        [ObservableProperty]
        private ObservableCollection<IssuancePoint> _issuancePoints = new();

        [ObservableProperty]
        private Balanza? _selectedBalanza;

        [ObservableProperty]
        private PuestoPC? _selectedPuestoPC;

        // Scale Properties
        [ObservableProperty]
        private string _scaleName = string.Empty;

        [ObservableProperty]
        private string _scalePort = "COM1";

        [ObservableProperty]
        private int _scaleBaudRate = 9600;

        // PuestoPC Properties
        [ObservableProperty]
        private string _machineName = Environment.MachineName;

        [ObservableProperty]
        private string _machineDescription = string.Empty;

        [ObservableProperty]
        private Balanza? _assignedBalanza;

        [ObservableProperty]
        private IssuancePoint? _assignedIssuancePoint;

        public IAsyncRelayCommand LoadDataCommand { get; }
        public IAsyncRelayCommand SaveScaleCommand { get; }
        public IAsyncRelayCommand<Balanza> DeleteScaleCommand { get; }
        public IAsyncRelayCommand SaveWorkstationCommand { get; }
        public IAsyncRelayCommand<PuestoPC> DeleteWorkstationCommand { get; }

        private async Task LoadDataAsync()
        {
            Balanzas = new ObservableCollection<Balanza>(await _context.Balanzas.ToListAsync());
            PuestosPC = new ObservableCollection<PuestoPC>(await _context.PuestosPC
                .Include(w => w.Balanza)
                .Include(w => w.IssuancePoint)
                .ToListAsync());
            IssuancePoints = new ObservableCollection<IssuancePoint>(await _context.IssuancePoints.ToListAsync());
        }

        private async Task SaveScaleAsync()
        {
            if (string.IsNullOrWhiteSpace(ScaleName)) return;

            if (SelectedBalanza == null)
            {
                var balanza = new Balanza
                {
                    Name = ScaleName,
                    PortName = ScalePort,
                    BaudRate = ScaleBaudRate
                };
                _context.Balanzas.Add(balanza);
            }
            else
            {
                SelectedBalanza.Name = ScaleName;
                SelectedBalanza.PortName = ScalePort;
                SelectedBalanza.BaudRate = ScaleBaudRate;
                _context.Balanzas.Update(SelectedBalanza);
            }

            await _context.SaveChangesAsync();
            ClearSelection();
            await LoadDataAsync();
        }

        private async Task DeleteScaleAsync(Balanza? balanza)
        {
            if (balanza == null) return;
            _context.Balanzas.Remove(balanza);
            await _context.SaveChangesAsync();
            await LoadDataAsync();
        }

        private async Task SaveWorkstationAsync()
        {
            if (string.IsNullOrWhiteSpace(MachineName)) return;

            if (SelectedPuestoPC == null)
            {
                var ws = new PuestoPC
                {
                    MachineName = MachineName,
                    Description = MachineDescription,
                    BalanzaId = AssignedBalanza?.Id,
                    IssuancePointId = AssignedIssuancePoint?.Id
                };
                _context.PuestosPC.Add(ws);
            }
            else
            {
                SelectedPuestoPC.MachineName = MachineName;
                SelectedPuestoPC.Description = MachineDescription;
                SelectedPuestoPC.BalanzaId = AssignedBalanza?.Id;
                SelectedPuestoPC.IssuancePointId = AssignedIssuancePoint?.Id;
                _context.PuestosPC.Update(SelectedPuestoPC);
            }

            await _context.SaveChangesAsync();
            ClearWorkstationSelection();
            await LoadDataAsync();
        }

        private async Task DeleteWorkstationAsync(PuestoPC? ws)
        {
            if (ws == null) return;
            _context.PuestosPC.Remove(ws);
            await _context.SaveChangesAsync();
            await LoadDataAsync();
        }

        partial void OnSelectedBalanzaChanged(Balanza? value)
        {
            if (value != null)
            {
                ScaleName = value.Name;
                ScalePort = value.PortName;
                ScaleBaudRate = value.BaudRate;
            }
        }

        partial void OnSelectedPuestoPCChanged(PuestoPC? value)
        {
            if (value != null)
            {
                MachineName = value.MachineName;
                MachineDescription = value.Description;
                AssignedBalanza = Balanzas.FirstOrDefault(s => s.Id == value.BalanzaId);
                AssignedIssuancePoint = IssuancePoints.FirstOrDefault(i => i.Id == value.IssuancePointId);
            }
        }

        [RelayCommand]
        private void ClearSelection()
        {
            SelectedBalanza = null;
            ScaleName = string.Empty;
            ScalePort = "COM1";
            ScaleBaudRate = 9600;
        }

        [RelayCommand]
        private void ClearWorkstationSelection()
        {
            SelectedPuestoPC = null;
            MachineName = Environment.MachineName;
            MachineDescription = string.Empty;
            AssignedBalanza = null;
            AssignedIssuancePoint = null;
        }
    }
}
