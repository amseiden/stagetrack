using Microsoft.EntityFrameworkCore;
using Stagetrack.SharedKernel.Models;

namespace Stagetrack.Inventory.Data;

public class InventoryDbContext : DbContext
{
    public InventoryDbContext(DbContextOptions<InventoryDbContext> options) : base(options)
    {
    }

    public DbSet<InventoryItem> InventoryItems { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<InventoryItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.SKU).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.LengthMm).IsRequired();
            entity.Property(e => e.WidthMm).IsRequired();
            entity.Property(e => e.HeightMm).IsRequired();
            entity.Property(e => e.WeightKg).IsRequired();
            entity.Property(e => e.StorageTemperatureMinC);
            entity.Property(e => e.StorageTemperatureMaxC);
            entity.Property(e => e.ExpirationDate);
            entity.Property(e => e.EntryDate);
            entity.Property(e => e.ExitDate);
            entity.Property(e => e.BatchNumber).HasMaxLength(100);
            entity.Property(e => e.SerialNumber).HasMaxLength(100);
            entity.Property(e => e.HandlingInstructions).HasMaxLength(500);
            entity.Property(e => e.PalletType).HasMaxLength(50);
            entity.Property(e => e.MaxStackingHeightMm);
            entity.Property(e => e.Barcode).HasMaxLength(100);
            entity.Property(e => e.RfidTag).HasMaxLength(100);
            entity.Property(e => e.OwnerCompanyId);
            entity.Property(e => e.IsActive).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt);
            
            // Additional properties for reporting
            entity.Property(e => e.QuantityOnHand).IsRequired();
            entity.Property(e => e.UnitPrice).IsRequired();
            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.CompanyId);
            entity.Property(e => e.ReorderPoint).IsRequired();

            // Add unique constraint on SKU
            entity.HasIndex(e => e.SKU).IsUnique();
            
            // Add index on commonly queried fields
            entity.HasIndex(e => e.IsActive);
            entity.HasIndex(e => e.EntryDate);
            entity.HasIndex(e => e.ExpirationDate);
            entity.HasIndex(e => e.OwnerCompanyId);
            entity.HasIndex(e => e.CompanyId);
            entity.HasIndex(e => e.Category);
        });
    }
} 