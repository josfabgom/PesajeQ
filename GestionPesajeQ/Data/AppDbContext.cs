using Microsoft.EntityFrameworkCore;
using GestionPesajeQ.Models;

namespace GestionPesajeQ.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Shipment> Shipments { get; set; }
        public DbSet<ShipmentItem> ShipmentItems { get; set; }
        public DbSet<Truck> Trucks { get; set; }
        public DbSet<Driver> Drivers { get; set; }
        public DbSet<PrePackedItem> PrePackedItems { get; set; }
        public DbSet<IssuancePoint> IssuancePoints { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Shipment>()
                .HasOne(s => s.OriginBranch)
                .WithMany()
                .HasForeignKey(s => s.OriginBranchId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Shipment>()
                .HasOne(s => s.DestinationBranch)
                .WithMany()
                .HasForeignKey(s => s.DestinationBranchId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
