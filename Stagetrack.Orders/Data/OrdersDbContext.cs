using Microsoft.EntityFrameworkCore;
using Stagetrack.SharedKernel.Models;

namespace Stagetrack.Orders.Data;

public class OrdersDbContext : DbContext
{
    public OrdersDbContext(DbContextOptions<OrdersDbContext> options) : base(options)
    {
    }

    public DbSet<Order> Orders { get; set; } = null!;
    public DbSet<OrderLine> OrderLines { get; set; } = null!;
    public DbSet<OrderEvent> OrderEvents { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Order configuration
        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.OrderNumber).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Type).IsRequired();
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.SourceCompanyId);
            entity.Property(e => e.DestinationCompanyId);
            entity.Property(e => e.ExpectedArrivalDate);
            entity.Property(e => e.PlannedShipDate);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt).IsRequired();
            entity.Property(e => e.CreatedByUserId).IsRequired();
            entity.Property(e => e.Barcode).HasMaxLength(100);
            entity.Property(e => e.IsCancelled).IsRequired();

            // Unique constraint on OrderNumber
            entity.HasIndex(e => e.OrderNumber).IsUnique();
            
            // Indexes for common queries
            entity.HasIndex(e => e.Type);
            entity.HasIndex(e => e.Status);
            entity.HasIndex(e => e.SourceCompanyId);
            entity.HasIndex(e => e.DestinationCompanyId);
            entity.HasIndex(e => e.CreatedAt);
            entity.HasIndex(e => e.IsCancelled);
        });

        // OrderLine configuration
        modelBuilder.Entity<OrderLine>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.OrderId).IsRequired();
            entity.Property(e => e.InventoryItemId).IsRequired();
            entity.Property(e => e.QuantityOrdered).IsRequired();
            entity.Property(e => e.QuantityProcessed).IsRequired();
            entity.Property(e => e.StorageLocationId);

            // Foreign key relationships
            entity.HasOne(e => e.Order)
                .WithMany(o => o.OrderLines)
                .HasForeignKey(e => e.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.InventoryItem)
                .WithMany()
                .HasForeignKey(e => e.InventoryItemId)
                .OnDelete(DeleteBehavior.Restrict);

            // Indexes
            entity.HasIndex(e => e.OrderId);
            entity.HasIndex(e => e.InventoryItemId);
        });

        // OrderEvent configuration
        modelBuilder.Entity<OrderEvent>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.OrderId).IsRequired();
            entity.Property(e => e.Timestamp).IsRequired();
            entity.Property(e => e.Action).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Note).HasMaxLength(500);
            entity.Property(e => e.UserId);

            // Foreign key relationship
            entity.HasOne(e => e.Order)
                .WithMany(o => o.OrderEvents)
                .HasForeignKey(e => e.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // Indexes
            entity.HasIndex(e => e.OrderId);
            entity.HasIndex(e => e.Timestamp);
            entity.HasIndex(e => e.UserId);
        });
    }
} 