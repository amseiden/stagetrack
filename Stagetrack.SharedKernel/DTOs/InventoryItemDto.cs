using System;

namespace Stagetrack.SharedKernel.DTOs;

public class InventoryItemDto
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
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

public class CreateInventoryItemDto
{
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
    public string? BatchNumber { get; set; }
    public string? SerialNumber { get; set; }
    public string? HandlingInstructions { get; set; }
    public string? PalletType { get; set; }
    public int? MaxStackingHeightMm { get; set; }
    public string? Barcode { get; set; }
    public string? RfidTag { get; set; }
    public Guid? OwnerCompanyId { get; set; }
}

public class UpdateInventoryItemDto
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int LengthMm { get; set; }
    public int WidthMm { get; set; }
    public int HeightMm { get; set; }
    public double WeightKg { get; set; }
    public double? StorageTemperatureMinC { get; set; }
    public double? StorageTemperatureMaxC { get; set; }
    public DateTime? ExpirationDate { get; set; }
    public DateTime? ExitDate { get; set; }
    public string? BatchNumber { get; set; }
    public string? SerialNumber { get; set; }
    public string? HandlingInstructions { get; set; }
    public string? PalletType { get; set; }
    public int? MaxStackingHeightMm { get; set; }
    public string? Barcode { get; set; }
    public string? RfidTag { get; set; }
    public Guid? OwnerCompanyId { get; set; }
} 