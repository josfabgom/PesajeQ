using System.ComponentModel.DataAnnotations;

namespace GestionPesajeQ.Models
{
    public class IssuancePoint
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty; // e.g. "Balanza 1", "PC Expedicion"

        [Required]
        public int Number { get; set; } // e.g. 1, 2, 5 (becomes 0001 in formatting)

        public int LastShipmentNumber { get; set; } // To keep track of sequence

        public string? DesktopName { get; set; } // To identify which PC it belongs to
    }
}
