using System;
using System.Collections.Generic;

namespace Stagetrack.SharedKernel.DTOs;

public class OrderDto
{
    public Guid Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public Guid? SourceCompanyId { get; set; }
    public Guid? DestinationCompanyId { get; set; }
    public DateTime? ExpectedArrivalDate { get; set; }
    public DateTime? PlannedShipDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public Guid CreatedByUserId { get; set; }
    public string? Barcode { get; set; }
    public bool IsCancelled { get; set; }
    public List<OrderLineDto> OrderLines { get; set; } = new();
    public List<OrderEventDto> OrderEvents { get; set; } = new();
}

public class OrderLineDto
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public Guid InventoryItemId { get; set; }
    public string InventoryItemName { get; set; } = string.Empty;
    public string InventoryItemSku { get; set; } = string.Empty;
    public int QuantityOrdered { get; set; }
    public int QuantityProcessed { get; set; }
    public Guid? StorageLocationId { get; set; }
}

public class OrderEventDto
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public DateTime Timestamp { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? Note { get; set; }
    public Guid? UserId { get; set; }
}

public class CreateOrderDto
{
    public string OrderNumber { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public Guid? SourceCompanyId { get; set; }
    public Guid? DestinationCompanyId { get; set; }
    public DateTime? ExpectedArrivalDate { get; set; }
    public DateTime? PlannedShipDate { get; set; }
    public string? Barcode { get; set; }
    public List<CreateOrderLineDto> OrderLines { get; set; } = new();
}

public class CreateOrderLineDto
{
    public Guid InventoryItemId { get; set; }
    public int QuantityOrdered { get; set; }
    public Guid? StorageLocationId { get; set; }
}

public class UpdateOrderStatusDto
{
    public string Status { get; set; } = string.Empty;
    public string? Note { get; set; }
}

public class FilterOrdersQueryDto
{
    private int _page = 1;
    private int _pageSize = 50;
    private const int MaxPageSize = 500;

    public int Page
    {
        get => _page;
        set => _page = value > 0 ? value : 1;
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = value > 0 && value <= MaxPageSize ? value : 50;
    }

    public string? Type { get; set; }
    public string? Status { get; set; }
    public Guid? CompanyId { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public bool? IsCancelled { get; set; }
} 