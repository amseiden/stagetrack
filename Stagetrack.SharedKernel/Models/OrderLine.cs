using System;

namespace Stagetrack.SharedKernel.Models;

public class OrderLine
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public Guid InventoryItemId { get; set; }
    public int QuantityOrdered { get; set; }
    public int QuantityProcessed { get; set; }
    public Guid? StorageLocationId { get; set; }
    
    // Navigation properties
    public virtual Order Order { get; set; } = null!;
    public virtual InventoryItem InventoryItem { get; set; } = null!;
} 