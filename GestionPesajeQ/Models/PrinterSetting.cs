using System.ComponentModel.DataAnnotations;

namespace GestionPesajeQ.Models
{
    public class PrinterSetting
    {
        [Key]
        public int Id { get; set; }

        public string? PrinterName { get; set; }

        public int LabelWidth { get; set; } = 100; // mm

        public int LabelHeight { get; set; } = 50; // mm

        public string ZplTemplate { get; set; } = "^XA\n^FO50,50^A0N,40,40^FD{ProductName}^FS\n^FO50,100^A0N,30,30^FDCOD: {ProductCode}^FS\n^FO50,150^A0N,50,50^FDPESO: {Weight} kg^FS\n^FO50,220^BY3^BCN,100,Y,N,N^FD{Barcode}^FS\n^XZ";
        public bool UseZebra { get; set; } = false;

        public string? VisualLayoutJson { get; set; }

        public int? PuestoPCId { get; set; }
        public virtual PuestoPC? PuestoPC { get; set; }
    }
}
