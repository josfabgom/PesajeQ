using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionPesajeQ.Models
{
    public class Shipment
    {
        [Key]
        public int Id { get; set; }

        [NotMapped]
        public bool IsSelected { get; set; }

        public int? IssuancePointId { get; set; }
        public IssuancePoint? IssuancePoint { get; set; }

        public string ShipmentNumber { get; set; } = string.Empty; // Nro de Remito
        public DateTime Date { get; set; } = DateTime.Now;

        public int? OriginBranchId { get; set; }
        public Branch? OriginBranch { get; set; }

        public int DestinationBranchId { get; set; }
        public Branch? DestinationBranch { get; set; }

        public int? TruckId { get; set; }
        public Truck? Truck { get; set; }

        public int? DriverId { get; set; }
        public Driver? Driver { get; set; }

        public int? DispatchId { get; set; }
        public Dispatch? Dispatch { get; set; }

        public List<ShipmentItem> Items { get; set; } = new();

        public decimal TotalWeight { get; set; }
        public string? Observations { get; set; }

        public ShipmentStatus Status { get; set; } = ShipmentStatus.Created;
        public DateTime? ShippedAt { get; set; }
        public DateTime? DeliveredAt { get; set; }
    }

    public class ShipmentItem
    {
        [Key]
        public int Id { get; set; }

        public int ShipmentId { get; set; }
        public Shipment? Shipment { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }

        public decimal Weight { get; set; }
        public DateTime WeighedAt { get; set; } = DateTime.Now;

        public string? Batch { get; set; } // Lote
        public DateTime? ExpiryDate { get; set; } // Vencimiento
        public string? OperatorName { get; set; } // Operador

        public bool IsReturned { get; set; } = false;
        public DateTime? ReturnedAt { get; set; }
    }
}
