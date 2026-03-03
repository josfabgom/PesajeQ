using System.Windows.Controls;
using System;
namespace GestionPesajeQ.Views
{
    public partial class PrinterSettingsView : UserControl
    {
        public PrinterSettingsView()
        {
            InitializeComponent();
        }

        private void Thumb_DragDelta(object sender, System.Windows.Controls.Primitives.DragDeltaEventArgs e)
        {
            var thumb = sender as System.Windows.Controls.Primitives.Thumb;
            if (thumb?.DataContext is ViewModels.LabelElementViewModel element)
            {
                element.X += e.HorizontalChange;
                element.Y += e.VerticalChange;
            }
        }

        private void ResizeThumb_DragDelta(object sender, System.Windows.Controls.Primitives.DragDeltaEventArgs e)
        {
            var thumb = sender as System.Windows.Controls.Primitives.Thumb;
            if (thumb?.DataContext is ViewModels.LabelElementViewModel element)
            {
                if (element.ElementType == "Rectangle" || element.ElementType == "Line")
                {
                    double newWidth = element.Width + e.HorizontalChange;
                    double newHeight = element.Height + e.VerticalChange;
                    if (newWidth > 0) element.Width = newWidth;
                    if (newHeight >= 0) element.Height = newHeight;
                }
                else
                {
                    double change = Math.Max(e.HorizontalChange, e.VerticalChange);
                    int newSize = element.FontSize + (int)Math.Round(change);

                    // Allow min 10, max 500 for font size
                    if (newSize >= 10 && newSize <= 500)
                    {
                        element.FontSize = newSize;
                    }
                }
            }
        }
    }
}
