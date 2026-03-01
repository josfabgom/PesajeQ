using System;
using System.ComponentModel.DataAnnotations;

namespace GestionPesajeQ.Models
{
    public class Product
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Code { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Description { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsActive { get; set; } = true;

        // Suggested fields for weighing
        public decimal UnitPrice { get; set; }

        // Category relationship
        public int? CategoryId { get; set; }
        public virtual Category? Category { get; set; }
    }
}
