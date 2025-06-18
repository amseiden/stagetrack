using System;
using System.Collections.Generic;

namespace Stagetrack.SharedKernel.Models;

public class InventoryItem
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int LengthMm { get; set; }
    public int WidthMm { get; set; }
    public int HeightMm { get; set; }
    public double WeightKg { get; set; }
    public double? StorageTemperatureMinC { get; set; }
    public double? StorageTemperatureMaxC { get; set; }
    public DateTime? ExpirationDate { get; set; }
    public DateTime? EntryDate { get; set; }
    public DateTime? ExitDate { get; set; }
    public string? BatchNumber { get; set; }
    public string? SerialNumber { get; set; }
    public string? HandlingInstructions { get; set; }
    public string? PalletType { get; set; }
    public int? MaxStackingHeightMm { get; set; }
    public string? Barcode { get; set; }
    public string? RfidTag { get; set; }
    public Guid? OwnerCompanyId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    
    // Additional properties for reporting
    public int QuantityOnHand { get; set; } = 0;
    public decimal UnitPrice { get; set; } = 0;
    public string Category { get; set; } = string.Empty;
    public Guid? CompanyId { get; set; }
    public int ReorderPoint { get; set; } = 0;
    
    // Navigation properties for reporting
    public virtual ICollection<OrderLine> OrderLines { get; set; } = new List<OrderLine>();
} 