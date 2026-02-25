using System.Windows;
using GestionPesajeQ.ViewModels;

namespace GestionPesajeQ
{
    public partial class MainWindow : Window
    {
        public MainWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}