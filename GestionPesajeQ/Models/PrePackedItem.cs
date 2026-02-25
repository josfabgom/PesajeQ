using System;
using System.ComponentModel.DataAnnotations;

namespace GestionPesajeQ.Models
{
    public class PrePackedItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Barcode { get; set; } = string.Empty;

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public decimal Weight { get; set; }
        public DateTime PackedAt { get; set; } = DateTime.Now;

        public bool IsShipped { get; set; } = false;
        public int? ShipmentId { get; set; } // Link to shipment when it's used
    }
}
