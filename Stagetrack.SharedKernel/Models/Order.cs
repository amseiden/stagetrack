using System;
using System.Collections.Generic;

namespace Stagetrack.SharedKernel.Models;

public class Order
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public OrderStatus Status { get; set; }
    public OrderType Type { get; set; }
    public List<OrderItem> Products { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public Guid CreatedById { get; set; }
    public string Notes { get; set; } = string.Empty;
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
    Draft,
    Pending,
    Processing,
    Completed,
    Cancelled
}

public enum OrderType
{
    Inbound,
    Outbound,
    Transfer
} 