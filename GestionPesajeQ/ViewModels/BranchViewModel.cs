using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GestionPesajeQ.Data;
using GestionPesajeQ.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace GestionPesajeQ.ViewModels
{
    public partial class BranchViewModel : ObservableObject
    {
        private readonly AppDbContext _context;

        [ObservableProperty]
        private ObservableCollection<Branch> _branches = new();

        [ObservableProperty]
        private string _branchName = string.Empty;

        [ObservableProperty]
        private string _branchCode = string.Empty;

        [ObservableProperty]
        private string _branchAddress = string.Empty;

        public BranchViewModel(AppDbContext context)
        {
            _context = context;
            LoadBranchesCommand.Execute(null);
        }

        [RelayCommand]
        private async Task LoadBranches()
        {
            Branches = new ObservableCollection<Branch>(await _context.Branches.ToListAsync());
        }

        [RelayCommand]
        private async Task SaveBranch()
        {
            if (string.IsNullOrEmpty(BranchName) || string.IsNullOrEmpty(BranchCode)) return;

            var branch = new Branch
            {
                Name = BranchName,
                Code = BranchCode,
                Address = BranchAddress
            };

            _context.Branches.Add(branch);
            await _context.SaveChangesAsync();
            await LoadBranches();

            BranchName = string.Empty;
            BranchCode = string.Empty;
            BranchAddress = string.Empty;
        }

        [RelayCommand]
        private async Task DeleteBranch(Branch branch)
        {
            _context.Branches.Remove(branch);
            await _context.SaveChangesAsync();
            await LoadBranches();
        }
    }
}
