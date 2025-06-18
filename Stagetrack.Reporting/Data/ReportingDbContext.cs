using Microsoft.EntityFrameworkCore;
using Stagetrack.SharedKernel.Models;

namespace Stagetrack.Reporting.Data;

public class ReportingDbContext : DbContext
{
    public ReportingDbContext(DbContextOptions<ReportingDbContext> options) : base(options)
    {
    }

    // Local reporting tables
    public DbSet<ReportLog> ReportLogs { get; set; } = null!;

    // Virtual DbSets for cross-database queries (these will be configured in services)
    public virtual DbSet<Order> Orders { get; set; } = null!;
    public virtual DbSet<OrderLine> OrderLines { get; set; } = null!;
    public virtual DbSet<InventoryItem> InventoryItems { get; set; } = null!;
    public virtual DbSet<Project> Projects { get; set; } = null!;
    public virtual DbSet<Stagetrack.SharedKernel.Models.Task> Tasks { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configure ReportLog
        modelBuilder.Entity<ReportLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ReportType).IsRequired().HasMaxLength(100);
            entity.Property(e => e.UserName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.QueryParameters).HasMaxLength(4000);
            entity.Property(e => e.GeneratedAt).IsRequired();
            entity.Property(e => e.ExecutionTime).IsRequired();
        });

        // Configure InventoryItem with additional properties
        modelBuilder.Entity<InventoryItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.SKU).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.QuantityOnHand).IsRequired();
            entity.Property(e => e.UnitPrice).IsRequired();
            entity.Property(e => e.ReorderPoint).IsRequired();
            entity.Property(e => e.CompanyId);
            entity.Property(e => e.OwnerCompanyId);
            entity.Property(e => e.IsActive).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt);
        });

        // Configure Project with additional properties
        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.EcosystemId).IsRequired().HasMaxLength(100);
            entity.Property(e => e.SystemId).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.Priority).IsRequired();
            entity.Property(e => e.Budget).IsRequired();
            entity.Property(e => e.CompanyId);
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.CompletedAt);
        });

        // Configure Task
        modelBuilder.Entity<Stagetrack.SharedKernel.Models.Task>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.ProjectId).IsRequired();
            entity.Property(e => e.AssignedTo).IsRequired();
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.CreatedAt).IsRequired();
            entity.Property(e => e.UpdatedAt);
        });

        // Configure virtual entities (these won't create tables in this context)
        modelBuilder.Entity<Order>().ToTable("Orders", schema: "orders");
        modelBuilder.Entity<OrderLine>().ToTable("OrderLines", schema: "orders");
        modelBuilder.Entity<InventoryItem>().ToTable("InventoryItems", schema: "inventory");
        modelBuilder.Entity<Project>().ToTable("Projects", schema: "projects");
        modelBuilder.Entity<Stagetrack.SharedKernel.Models.Task>().ToTable("Tasks", schema: "projects");
    }
} 