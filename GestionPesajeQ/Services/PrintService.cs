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
        void PrintItemTicket(ShipmentItem item, string branchName);
        void PrintRouteSheet(Truck truck, Driver driver, List<Shipment> shipments);
    }

    public class TicketPrintService : IPrintService
    {
        public void PrintItemTicket(ShipmentItem item, string branchName)
        {
            PrintDialog printDialog = new PrintDialog();

            // For now, we simulate printing to a 80mm thermal printer style
            // in a real scenario we might use a fixed page size

            FlowDocument doc = new FlowDocument();
            doc.PagePadding = new Thickness(10);
            doc.ColumnWidth = 300; // Typical for 80mm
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

            // Simulating a Barcode placeholder
            doc.Blocks.Add(new Paragraph(new Run("|| || || || || || || || || ||")) { FontSize = 24, TextAlignment = TextAlignment.Center, Margin = new Thickness(0, 10, 0, 0) });
            doc.Blocks.Add(new Paragraph(new Run($"{item.Product?.Code}-{item.Id}")) { TextAlignment = TextAlignment.Center });

            IDocumentPaginatorSource idpSource = doc;
            // In a real app we would show dialog or print directly to specific printer
            // printDialog.PrintDocument(idpSource.DocumentPaginator, "Ticket de Pesaje");

            MessageBox.Show($"Imprimiendo Ticket para {item.Product?.Description}\nPeso: {item.Weight}kg\nDestino: {branchName}", "Impresión de Ticket");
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

            MessageBox.Show($"Generando Hoja de Ruta\nCamión: {truck.LicensePlate}\nTotal Carga: {totalCarga:N2}kg\nRemitos: {shipments.Count}", "Hoja de Ruta Generada");
        }
    }
}
