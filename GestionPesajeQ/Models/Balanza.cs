using System.ComponentModel.DataAnnotations;

namespace GestionPesajeQ.Models
{
    public class Balanza
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string PortName { get; set; } = "COM1";

        public int BaudRate { get; set; } = 9600;

        public bool IsActive { get; set; } = true;
    }
}
