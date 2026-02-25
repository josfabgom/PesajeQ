using System.ComponentModel.DataAnnotations;

namespace GestionPesajeQ.Models
{
    public class Truck
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string LicensePlate { get; set; } = string.Empty; // Patente

        [StringLength(50)]
        public string Brand { get; set; } = string.Empty;

        [StringLength(50)]
        public string Model { get; set; } = string.Empty;

        public decimal DefaultTara { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class Driver
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [StringLength(20)]
        public string Dni { get; set; } = string.Empty;

        [StringLength(50)]
        public string LicenseNumber { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}
