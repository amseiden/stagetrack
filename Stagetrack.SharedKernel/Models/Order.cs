using System;
using System.Collections.Generic;

namespace Stagetrack.SharedKernel.Models;

public class Order
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public OrderType Type { get; set; }
    public OrderStatus Status { get; set; }
    public Guid? SourceCompanyId { get; set; }
    public Guid? DestinationCompanyId { get; set; }
    public DateTime? ExpectedArrivalDate { get; set; }
    public DateTime? PlannedShipDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public Guid CreatedByUserId { get; set; }
    public string? Barcode { get; set; }
    public bool IsCancelled { get; set; }
    
    // Navigation properties
    public virtual ICollection<OrderLine> OrderLines { get; set; } = new List<OrderLine>();
    public virtual ICollection<OrderEvent> OrderEvents { get; set; } = new List<OrderEvent>();
}

public class OrderItem
{
    public Guid Id { get; set; }
    public Guid InventoryItemId { get; set; }
    public decimal Quantity { get; set; }
    public string Notes { get; set; } = string.Empty;
}

public enum OrderStatus
{
    Pending,
    Received,
    Picked,
    Packed,
    Shipped,
    Cancelled
}

public enum OrderType
{
    Inbound,
    Outbound
} 