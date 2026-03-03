using System.ComponentModel.DataAnnotations;

namespace GestionPesajeQ.Models
{
    public class PuestoPC
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string MachineName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int? BalanzaId { get; set; }
        public Balanza? Balanza { get; set; }

        public int? IssuancePointId { get; set; }
        public IssuancePoint? IssuancePoint { get; set; }
    }
}
