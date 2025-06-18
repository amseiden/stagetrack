using System;
using System.Collections.Generic;

namespace Stagetrack.SharedKernel.DTOs;

public class InventorySummaryDto
{
    public int TotalItems { get; set; }
    public int ActiveItems { get; set; }
    public int InactiveItems { get; set; }
    public decimal TotalValue { get; set; }
    public decimal AverageWeight { get; set; }
    public int ItemsWithLowStock { get; set; }
    public int ItemsOutOfStock { get; set; }
    public Dictionary<string, int> ItemsByCategory { get; set; } = new();
    public DateTime ReportDate { get; set; }
}

public class OrderStatusDto
{
    public int TotalOrders { get; set; }
    public int PendingOrders { get; set; }
    public int ReceivedOrders { get; set; }
    public int PickedOrders { get; set; }
    public int PackedOrders { get; set; }
    public int ShippedOrders { get; set; }
    public int CancelledOrders { get; set; }
    public int InboundOrders { get; set; }
    public int OutboundOrders { get; set; }
    public decimal AverageOrderValue { get; set; }
    public Dictionary<string, int> OrdersByStatus { get; set; } = new();
    public Dictionary<string, int> OrdersByType { get; set; } = new();
    public DateTime ReportDate { get; set; }
}

public class ProjectActivityDto
{
    public int TotalProjects { get; set; }
    public int ActiveProjects { get; set; }
    public int CompletedProjects { get; set; }
    public int OnHoldProjects { get; set; }
    public int CancelledProjects { get; set; }
    public decimal TotalProjectValue { get; set; }
    public decimal AverageProjectDuration { get; set; }
    public Dictionary<string, int> ProjectsByStatus { get; set; } = new();
    public Dictionary<string, int> ProjectsByPriority { get; set; } = new();
    public List<ProjectSummaryDto> RecentProjects { get; set; } = new();
    public DateTime ReportDate { get; set; }
}

public class ProjectSummaryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public int TaskCount { get; set; }
    public int CompletedTasks { get; set; }
}

public class TopItemDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public int TotalQuantity { get; set; }
    public int OrderCount { get; set; }
    public decimal TotalValue { get; set; }
    public decimal AverageOrderValue { get; set; }
    public string Category { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public class StockAgingDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public int CurrentStock { get; set; }
    public int DaysInStock { get; set; }
    public string AgingCategory { get; set; } = string.Empty; // New, 30-60 days, 60-90 days, 90+ days
    public decimal StockValue { get; set; }
    public DateTime LastMovementDate { get; set; }
    public string CompanyName { get; set; } = string.Empty;
}

public class ReportQueryDto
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

    public Guid? CompanyId { get; set; }
    public DateTime? DateFrom { get; set; }
    public DateTime? DateTo { get; set; }
    public string? SortBy { get; set; }
    public string? SortOrder { get; set; } // "asc" or "desc"
    public string? Category { get; set; }
    public string? Status { get; set; }
}

public class ReportLogDto
{
    public Guid Id { get; set; }
    public string ReportType { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; }
    public string QueryParameters { get; set; } = string.Empty;
    public int ResultCount { get; set; }
    public TimeSpan ExecutionTime { get; set; }
} 