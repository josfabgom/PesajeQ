using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Documents;
using GestionPesajeQ.Models;

namespace GestionPesajeQ.Services
{
    public interface IPrintService
    {
        Task PrintItemTicketAsync(ShipmentItem item, string branchName);
        Task PrintPrePackedLabelAsync(PrePackedItem item);
        void PrintRouteSheet(Truck truck, Driver driver, List<Shipment> shipments);
    }

    public class TicketPrintService : IPrintService
    {
        private readonly ISettingsService _settingsService;

        public TicketPrintService(ISettingsService settingsService)
        {
            _settingsService = settingsService;
        }

        public async Task PrintItemTicketAsync(ShipmentItem item, string branchName)
        {
            var printerSetting = await _settingsService.GetPrinterSettingAsync(Environment.MachineName);

            if (printerSetting != null && printerSetting.UseZebra && !string.IsNullOrEmpty(printerSetting.PrinterName))
            {
                string zpl = printerSetting.ZplTemplate
                    .Replace("{ProductName}", item.Product?.Description ?? "PRODUCTO")
                    .Replace("{ProductCode}", item.Product?.Code ?? "0000")
                    .Replace("{Weight}", item.Weight.ToString("N2"))
                    .Replace("{Barcode}", $"{item.Product?.Code}-{item.Id}")
                    .Replace("{Lote}", item.Batch ?? "N/A")
                    .Replace("{Vencimiento}", item.ExpiryDate?.ToShortDateString() ?? "N/A")
                    .Replace("{Sucursal}", branchName);

                RawPrinterHelper.SendStringToPrinter(printerSetting.PrinterName, zpl);
                return;
            }

            // Fallback to flow document simulation
            PrintDialog printDialog = new PrintDialog();
            FlowDocument doc = new FlowDocument();
            doc.PagePadding = new Thickness(10);
            doc.ColumnWidth = 300;
            doc.FontFamily = new FontFamily("Segoe UI");

            Paragraph header = new Paragraph(new Bold(new Run("TICKET DE PESAJE"))) { FontSize = 18, TextAlignment = TextAlignment.Center };
            doc.Blocks.Add(header);
            doc.Blocks.Add(new Paragraph(new Run("------------------------------------------")) { TextAlignment = TextAlignment.Center });
            doc.Blocks.Add(new Paragraph(new Run($"Fecha: {DateTime.Now:G}")));
            doc.Blocks.Add(new Paragraph(new Run($"Sucursal Destino: {branchName}")));
            doc.Blocks.Add(new Paragraph(new Run($"Operador: {item.OperatorName ?? "Sistema"}")));
            doc.Blocks.Add(new Paragraph(new Run("------------------------------------------")));
            doc.Blocks.Add(new Paragraph(new Bold(new Run($"Articulo: {item.Product?.Description}"))) { FontSize = 14 });
            doc.Blocks.Add(new Paragraph(new Run($"Codigo: {item.Product?.Code}")));
            doc.Blocks.Add(new Paragraph(new Run($"Lote: {item.Batch ?? "N/A"}")));
            doc.Blocks.Add(new Paragraph(new Run($"Vencimiento: {item.ExpiryDate?.ToShortDateString() ?? "N/A"}")));
            doc.Blocks.Add(new Paragraph(new Run("------------------------------------------")));

            Paragraph weightPara = new Paragraph(new Bold(new Run($"PESO: {item.Weight:N2} kg"))) { FontSize = 22, TextAlignment = TextAlignment.Center };
            doc.Blocks.Add(weightPara);
            doc.Blocks.Add(new Paragraph(new Run("|| || || || || || || || || ||")) { FontSize = 24, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 10, 0, 0) });
            doc.Blocks.Add(new Paragraph(new Run($"{item.Product?.Code}-{item.Id}")) { TextAlignment = TextAlignment.Center });

            // MessageBox.Show($"Simulado: Imprimiendo Ticket para {item.Product?.Description}\nPeso: {item.Weight}kg", "Impresión de Ticket");
        }

        public async Task PrintPrePackedLabelAsync(PrePackedItem item)
        {
            var printerSetting = await _settingsService.GetPrinterSettingAsync(Environment.MachineName);

            if (printerSetting != null && printerSetting.UseZebra && !string.IsNullOrEmpty(printerSetting.PrinterName))
            {
                string zpl = printerSetting.ZplTemplate
                    .Replace("{ProductName}", item.Product?.Description ?? "PRODUCTO")
                    .Replace("{ProductCode}", item.Product?.Code ?? "0000")
                    .Replace("{Weight}", item.Weight.ToString("N2"))
                    .Replace("{Barcode}", item.Barcode)
                    .Replace("{Lote}", "PREPACK")
                    .Replace("{Vencimiento}", DateTime.Now.AddMonths(3).ToShortDateString())
                    .Replace("{Sucursal}", "S/D");

                RawPrinterHelper.SendStringToPrinter(printerSetting.PrinterName, zpl);
            }
        }

        public void PrintRouteSheet(Truck truck, Driver driver, List<Shipment> shipments)
        {
            FlowDocument doc = new FlowDocument();
            doc.PagePadding = new Thickness(40);
            doc.FontFamily = new FontFamily("Segoe UI");

            Paragraph title = new Paragraph(new Bold(new Run("HOJA DE RUTA - DESPACHO"))) { FontSize = 24, TextAlignment = TextAlignment.Center };
            doc.Blocks.Add(title);

            Paragraph logisInfo = new Paragraph();
            logisInfo.Inlines.Add(new Bold(new Run("Fecha: ")));
            logisInfo.Inlines.Add(new Run($"{DateTime.Now:G}\n"));
            logisInfo.Inlines.Add(new Bold(new Run("Camión: ")));
            logisInfo.Inlines.Add(new Run($"{truck.LicensePlate} ({truck.Brand})\n"));
            logisInfo.Inlines.Add(new Bold(new Run("Chofer: ")));
            logisInfo.Inlines.Add(new Run($"{driver.FullName} (DNI: {driver.Dni})"));
            doc.Blocks.Add(logisInfo);

            doc.Blocks.Add(new Paragraph(new Run("DETALLE DE ENTREGAS")) { FontWeight = FontWeights.Bold, Margin = new Thickness(0, 20, 0, 10) });

            Table table = new Table();
            table.Columns.Add(new TableColumn() { Width = new GridLength(100) });
            table.Columns.Add(new TableColumn() { Width = new GridLength(250) });
            table.Columns.Add(new TableColumn() { Width = new GridLength(100) });

            TableRowGroup group = new TableRowGroup();
            TableRow headerRow = new TableRow();
            headerRow.Cells.Add(new TableCell(new Paragraph(new Bold(new Run("Remito")))));
            headerRow.Cells.Add(new TableCell(new Paragraph(new Bold(new Run("Destino / Sucursal")))));
            headerRow.Cells.Add(new TableCell(new Paragraph(new Bold(new Run("Peso Total")))));
            group.Rows.Add(headerRow);

            foreach (var ship in shipments)
            {
                TableRow row = new TableRow();
                row.Cells.Add(new TableCell(new Paragraph(new Run(ship.ShipmentNumber))));
                row.Cells.Add(new TableCell(new Paragraph(new Run(ship.DestinationBranch?.Name ?? "N/A"))));
                row.Cells.Add(new TableCell(new Paragraph(new Run($"{ship.TotalWeight:N2} kg"))));
                group.Rows.Add(row);
            }
            table.RowGroups.Add(group);
            doc.Blocks.Add(table);

            decimal totalCarga = shipments.Sum(s => s.TotalWeight);
            doc.Blocks.Add(new Paragraph(new Bold(new Run($"CARGA TOTAL DEL CAMIÓN: {totalCarga:N2} kg"))) { FontSize = 18, Margin = new Thickness(0, 30, 0, 0) });
        }
    }
}
