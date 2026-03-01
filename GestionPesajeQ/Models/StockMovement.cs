using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionPesajeQ.Models
{
    public enum MovementType
    {
        Entry,      // Ingreso (Compra/Producción)
        Exit,       // Egreso (Venta/Desperdicio)
        TransferIn, // Ingreso por Transferencia
        TransferOut, // Egreso por Transferencia
        Adjustment   // Ajuste Manual
    }

    public class StockMovement
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int ProductId { get; set; }

        [ForeignKey("ProductId")]
        public virtual Product? Product { get; set; }

        [Required]
        public int BranchId { get; set; }

        [ForeignKey("BranchId")]
        public virtual Branch? Branch { get; set; }

        public MovementType Type { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Weight { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;

        [StringLength(500)]
        public string? Note { get; set; }

        public string? Reference { get; set; } // Numero de Remito, Factura, etc.

        public string? OperatorName { get; set; }
    }
}
