using System.ComponentModel.DataAnnotations;

namespace GestionPesajeQ.Models
{
    public class SystemSetting
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string CompanyName { get; set; } = "Gestion Pesaje Q";

        [StringLength(200)]
        public string Address { get; set; } = string.Empty;

        [StringLength(50)]
        public string Phone { get; set; } = string.Empty;

        public string? LogoBase64 { get; set; }

        public string? Email { get; set; }

        public string? Website { get; set; }

        public int? DefaultOriginBranchId { get; set; }
        public virtual Branch? DefaultOriginBranch { get; set; }

        public bool IsDarkMode { get; set; } = false;
    }
}
