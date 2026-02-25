using System.Windows.Controls;
using GestionPesajeQ.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace GestionPesajeQ.Views
{
    public partial class ProductView : UserControl
    {
        public ProductView()
        {
            InitializeComponent();
            // In a real navigation scenario, DataContext would be set by the parent or a ViewLocator
            // For simplicity in this demo, we'll use the ServiceProvider if available, 
            // but usually this is handled via DataTemplates in App.xaml
        }
    }
}
