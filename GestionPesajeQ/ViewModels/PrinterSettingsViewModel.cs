using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GestionPesajeQ.Models;
using GestionPesajeQ.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing.Printing;
using System.Linq;
using System.Threading.Tasks;
using System.Text.Json;
using System.Threading.Tasks;

namespace GestionPesajeQ.ViewModels
{
    public class LabelElementDto
    {
        public string ElementType { get; set; } = "Text";
        public string Value { get; set; } = "";
        public double X { get; set; }
        public double Y { get; set; }
        public int FontSize { get; set; }
        public double Width { get; set; } = 100;
        public double Height { get; set; } = 10;
    }

    public partial class LabelElementViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _elementType = "Text";

        [ObservableProperty]
        private string _value = "{ProductName}";

        [ObservableProperty]
        private double _x = 50;

        [ObservableProperty]
        private double _y = 50;

        [ObservableProperty]
        private int _fontSize = 30;

        [ObservableProperty]
        private double _width = 100;

        [ObservableProperty]
        private double _height = 10;
    }

    public partial class PrinterSettingsViewModel : ObservableObject
    {
        private readonly ISettingsService _settingsService;
        private PrinterSetting _currentSetting = new();

        [ObservableProperty]
        private ObservableCollection<string> _availablePrinters = new();

        [ObservableProperty]
        private string? _selectedPrinter;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanvasWidth))]
        private int _labelWidth = 100;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanvasHeight))]
        private int _labelHeight = 50;

        public int CanvasWidth => LabelWidth * 8; // Simulate 8dots/mm (203 dpi)
        public int CanvasHeight => LabelHeight * 8;


        [ObservableProperty]
        private string _zplTemplate = string.Empty;

        [ObservableProperty]
        private bool _useZebra;

        [ObservableProperty]
        private ObservableCollection<LabelElementViewModel> _visualElements = new();

        [ObservableProperty]
        private LabelElementViewModel? _selectedElement;

        public PrinterSettingsViewModel(ISettingsService settingsService)
        {
            _settingsService = settingsService;
            LoadPrinters();
            _ = LoadSettingsAsync();
        }

        private void LoadPrinters()
        {
            try
            {
                var printers = PrinterSettings.InstalledPrinters.Cast<string>().ToList();
                AvailablePrinters = new ObservableCollection<string>(printers);
            }
            catch
            {
                AvailablePrinters = new ObservableCollection<string> { "Default Zebra" };
            }
        }

        private async Task LoadSettingsAsync()
        {
            _currentSetting = await _settingsService.GetPrinterSettingAsync(Environment.MachineName);
            SelectedPrinter = _currentSetting.PrinterName;
            LabelWidth = _currentSetting.LabelWidth;
            LabelHeight = _currentSetting.LabelHeight;
            ZplTemplate = _currentSetting.ZplTemplate;
            UseZebra = _currentSetting.UseZebra;

            LoadVisualElements();
        }

        private void LoadVisualElements()
        {
            if (!string.IsNullOrEmpty(_currentSetting.VisualLayoutJson))
            {
                try
                {
                    var dtos = JsonSerializer.Deserialize<List<LabelElementDto>>(_currentSetting.VisualLayoutJson);
                    if (dtos != null)
                    {
                        VisualElements.Clear();
                        foreach (var dto in dtos)
                        {
                            VisualElements.Add(new LabelElementViewModel
                            {
                                ElementType = dto.ElementType,
                                Value = dto.Value,
                                X = dto.X,
                                Y = dto.Y,
                                FontSize = dto.FontSize,
                                Width = dto.Width,
                                Height = dto.Height
                            });
                        }
                    }
                }
                catch { }
            }

            if (!VisualElements.Any())
            {
                // default visual template
                VisualElements.Add(new LabelElementViewModel { ElementType = "Text", Value = "{ProductName}", X = 50, Y = 50, FontSize = 40 });
                VisualElements.Add(new LabelElementViewModel { ElementType = "Text", Value = "COD: {ProductCode}", X = 50, Y = 100, FontSize = 30 });
                VisualElements.Add(new LabelElementViewModel { ElementType = "Text", Value = "PESO: {Weight} kg", X = 50, Y = 150, FontSize = 50 });
                VisualElements.Add(new LabelElementViewModel { ElementType = "Barcode", Value = "{Barcode}", X = 50, Y = 220, FontSize = 100 });
            }
        }

        [RelayCommand]
        private void AddText()
        {
            var el = new LabelElementViewModel { ElementType = "Text", Value = "Nuevo Texto", X = 10, Y = 10, FontSize = 30 };
            VisualElements.Add(el);
            SelectedElement = el;
        }

        [RelayCommand]
        private void AddBarcode()
        {
            var el = new LabelElementViewModel { ElementType = "Barcode", Value = "{Barcode}", X = 10, Y = 100, FontSize = 80 };
            VisualElements.Add(el);
            SelectedElement = el;
        }

        [RelayCommand]
        private void AddRectangle()
        {
            var el = new LabelElementViewModel { ElementType = "Rectangle", Value = "", X = 10, Y = 10, Width = 100, Height = 50, FontSize = 3 }; // FontSize used as border thickness
            VisualElements.Add(el);
            SelectedElement = el;
        }

        [RelayCommand]
        private void AddLine()
        {
            var el = new LabelElementViewModel { ElementType = "Line", Value = "", X = 10, Y = 10, Width = 200, Height = 3, FontSize = 3 }; // Height/FontSize determines line thickness
            VisualElements.Add(el);
            SelectedElement = el;
        }

        [RelayCommand]
        private void RemoveElement(LabelElementViewModel? element)
        {
            if (element != null)
            {
                VisualElements.Remove(element);
                SelectedElement = null;
            }
        }

        [RelayCommand]
        private void GenerateZpl()
        {
            var sb = new System.Text.StringBuilder();
            sb.AppendLine("^XA");
            foreach (var el in VisualElements)
            {
                if (el.ElementType == "Text")
                    sb.AppendLine($"^FO{(int)el.X},{(int)el.Y}^A0N,{el.FontSize},{el.FontSize}^FD{el.Value}^FS");
                else if (el.ElementType == "Barcode")
                    sb.AppendLine($"^FO{(int)el.X},{(int)el.Y}^BY3^BCN,{el.FontSize},Y,N,N^FD{el.Value}^FS");
                else if (el.ElementType == "Rectangle" || el.ElementType == "Line")
                    sb.AppendLine($"^FO{(int)el.X},{(int)el.Y}^GB{(int)el.Width},{(int)el.Height},{Math.Max(1, el.FontSize)}^FS");
            }
            sb.AppendLine("^XZ");
            ZplTemplate = sb.ToString();
            System.Windows.MessageBox.Show("Plantilla ZPL generada exitosamente a partir del diseño visual.", "Diseñador Visual");
        }

        [RelayCommand]
        private async Task SaveSettingsAsync()
        {
            _currentSetting.PrinterName = SelectedPrinter;
            _currentSetting.LabelWidth = LabelWidth;
            _currentSetting.LabelHeight = LabelHeight;
            _currentSetting.ZplTemplate = ZplTemplate;
            _currentSetting.UseZebra = UseZebra;

            var dtos = VisualElements.Select(v => new LabelElementDto
            {
                ElementType = v.ElementType,
                Value = v.Value,
                X = v.X,
                Y = v.Y,
                FontSize = v.FontSize,
                Width = v.Width,
                Height = v.Height
            }).ToList();
            _currentSetting.VisualLayoutJson = JsonSerializer.Serialize(dtos);

            await _settingsService.SavePrinterSettingAsync(_currentSetting);
            System.Windows.MessageBox.Show("Configuración de impresora Zebra guardada con éxito.", "Configuración");
        }

        [RelayCommand]
        private void TestPrint()
        {
            // Placeholder for testing the ZPL output
            System.Windows.MessageBox.Show("Simulando impresión de prueba con ZPL:\n\n" + ZplTemplate.Replace("{ProductName}", "PRUEBA").Replace("{Weight}", "12.34"), "Prueba de Impresión");
        }
    }
}
