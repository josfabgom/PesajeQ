using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GestionPesajeQ.Models
{
    public enum DispatchStatus
    {
        InTransit,
        Delivered,
        Cancelled
    }

    public class Dispatch
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string DispatchNumber { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int TruckId { get; set; }
        public virtual Truck? Truck { get; set; }

        public int DriverId { get; set; }
        public virtual Driver? Driver { get; set; }

        public virtual List<Shipment> Shipments { get; set; } = new();

        public decimal TotalWeight { get; set; }

        public DispatchStatus Status { get; set; } = DispatchStatus.InTransit;

        public string? Observations { get; set; }
    }
}
