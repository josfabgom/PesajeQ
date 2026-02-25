using System;

namespace GestionPesajeQ.Models
{
    public class AuditLog
    {
        public int Id { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public string? Username { get; set; }
        public string Action { get; set; } = string.Empty; // e.g., Login, Save Shipment, Edit User
        public string Module { get; set; } = string.Empty; // e.g., Security, Shipments, Products
        public string Details { get; set; } = string.Empty; // Detailed description
        public string? MachineName { get; set; } = Environment.MachineName;
    }
}
