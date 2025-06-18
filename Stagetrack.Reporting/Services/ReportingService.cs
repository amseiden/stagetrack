using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Stagetrack.SharedKernel.DTOs;
using Stagetrack.SharedKernel.Models;
using Stagetrack.Reporting.Data;
using Task = System.Threading.Tasks.Task;
using TaskStatus = Stagetrack.SharedKernel.Models.TaskStatus;

namespace Stagetrack.Reporting.Services;

public interface IReportingService
{
    Task<InventorySummaryDto> GetInventorySummaryAsync(ReportQueryDto query, Guid userId, string userName);
    Task<OrderStatusDto> GetOrdersSummaryAsync(ReportQueryDto query, Guid userId, string userName);
    Task<ProjectActivityDto> GetProjectActivityAsync(ReportQueryDto query, Guid userId, string userName);
    Task<PaginatedResult<TopItemDto>> GetTopItemsAsync(ReportQueryDto query, Guid userId, string userName);
    Task<PaginatedResult<StockAgingDto>> GetStockAgingAsync(ReportQueryDto query, Guid userId, string userName);
}

public class ReportingService : IReportingService
{
    private readonly ReportingDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<ReportingService> _logger;
    private readonly ICrossDatabaseService _crossDatabaseService;

    public ReportingService(ReportingDbContext context, IMapper mapper, ILogger<ReportingService> logger, ICrossDatabaseService crossDatabaseService)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
        _crossDatabaseService = crossDatabaseService;
    }

    public async Task<InventorySummaryDto> GetInventorySummaryAsync(ReportQueryDto query, Guid userId, string userName)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            using var inventoryContext = await _crossDatabaseService.GetInventoryDbContextAsync();
            var inventoryQuery = inventoryContext.Set<InventoryItem>().AsQueryable();

            // Apply filters
            if (query.CompanyId.HasValue)
            {
                inventoryQuery = inventoryQuery.Where(i => i.CompanyId == query.CompanyId.Value || i.OwnerCompanyId == query.CompanyId.Value);
            }

            if (query.DateFrom.HasValue)
            {
                inventoryQuery = inventoryQuery.Where(i => i.CreatedAt >= query.DateFrom.Value);
            }

            if (query.DateTo.HasValue)
            {
                inventoryQuery = inventoryQuery.Where(i => i.CreatedAt <= query.DateTo.Value);
            }

            var inventoryItems = await inventoryQuery.ToListAsync();

            var summary = new InventorySummaryDto
            {
                TotalItems = inventoryItems.Count,
                ActiveItems = inventoryItems.Count(i => i.IsActive),
                InactiveItems = inventoryItems.Count(i => !i.IsActive),
                TotalValue = inventoryItems.Sum(i => i.UnitPrice * i.QuantityOnHand),
                AverageWeight = inventoryItems.Any() ? (decimal)inventoryItems.Average(i => i.WeightKg) : 0,
                ItemsWithLowStock = inventoryItems.Count(i => i.QuantityOnHand <= i.ReorderPoint && i.QuantityOnHand > 0),
                ItemsOutOfStock = inventoryItems.Count(i => i.QuantityOnHand == 0),
                ItemsByCategory = inventoryItems.GroupBy(i => i.Category)
                    .ToDictionary(g => g.Key, g => g.Count()),
                ReportDate = DateTime.UtcNow
            };

            await LogReportGeneration("InventorySummary", query, userId, userName, inventoryItems.Count, stopwatch.Elapsed);
            
            return summary;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating inventory summary report");
            throw;
        }
    }

    public async Task<OrderStatusDto> GetOrdersSummaryAsync(ReportQueryDto query, Guid userId, string userName)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            using var ordersContext = await _crossDatabaseService.GetOrdersDbContextAsync();
            var ordersQuery = ordersContext.Set<Order>().AsQueryable();

            // Apply filters
            if (query.CompanyId.HasValue)
            {
                ordersQuery = ordersQuery.Where(o => o.SourceCompanyId == query.CompanyId.Value || 
                                                   o.DestinationCompanyId == query.CompanyId.Value);
            }

            if (query.DateFrom.HasValue)
            {
                ordersQuery = ordersQuery.Where(o => o.CreatedAt >= query.DateFrom.Value);
            }

            if (query.DateTo.HasValue)
            {
                ordersQuery = ordersQuery.Where(o => o.CreatedAt <= query.DateTo.Value);
            }

            var orders = await ordersQuery.ToListAsync();

            var summary = new OrderStatusDto
            {
                TotalOrders = orders.Count,
                PendingOrders = orders.Count(o => o.Status == OrderStatus.Pending),
                ReceivedOrders = orders.Count(o => o.Status == OrderStatus.Received),
                PickedOrders = orders.Count(o => o.Status == OrderStatus.Picked),
                PackedOrders = orders.Count(o => o.Status == OrderStatus.Packed),
                ShippedOrders = orders.Count(o => o.Status == OrderStatus.Shipped),
                CancelledOrders = orders.Count(o => o.Status == OrderStatus.Cancelled),
                InboundOrders = orders.Count(o => o.Type == OrderType.Inbound),
                OutboundOrders = orders.Count(o => o.Type == OrderType.Outbound),
                AverageOrderValue = orders.Any() ? (decimal)orders.Average(o => o.OrderLines.Sum(ol => ol.QuantityOrdered)) : 0,
                OrdersByStatus = orders.GroupBy(o => o.Status.ToString())
                    .ToDictionary(g => g.Key, g => g.Count()),
                OrdersByType = orders.GroupBy(o => o.Type.ToString())
                    .ToDictionary(g => g.Key, g => g.Count()),
                ReportDate = DateTime.UtcNow
            };

            await LogReportGeneration("OrdersSummary", query, userId, userName, orders.Count, stopwatch.Elapsed);
            
            return summary;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating orders summary report");
            throw;
        }
    }

    public async Task<ProjectActivityDto> GetProjectActivityAsync(ReportQueryDto query, Guid userId, string userName)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            using var projectsContext = await _crossDatabaseService.GetProjectsDbContextAsync();
            var projectsQuery = projectsContext.Set<Project>().AsQueryable();

            // Apply filters
            if (query.CompanyId.HasValue)
            {
                projectsQuery = projectsQuery.Where(p => p.CompanyId == query.CompanyId.Value);
            }

            if (query.DateFrom.HasValue)
            {
                projectsQuery = projectsQuery.Where(p => p.CreatedAt >= query.DateFrom.Value);
            }

            if (query.DateTo.HasValue)
            {
                projectsQuery = projectsQuery.Where(p => p.CreatedAt <= query.DateTo.Value);
            }

            var projects = await projectsQuery.ToListAsync();

            var summary = new ProjectActivityDto
            {
                TotalProjects = projects.Count,
                ActiveProjects = projects.Count(p => p.Status == ProjectStatus.InProgress),
                CompletedProjects = projects.Count(p => p.Status == ProjectStatus.Completed),
                OnHoldProjects = projects.Count(p => p.Status == ProjectStatus.OnHold),
                CancelledProjects = projects.Count(p => p.Status == ProjectStatus.Cancelled),
                TotalProjectValue = projects.Sum(p => p.Budget),
                AverageProjectDuration = projects.Any() ? (decimal)(projects.Average(p => p.CompletedAt.HasValue ? (p.CompletedAt.Value - p.CreatedAt).TotalDays : (DateTime.UtcNow - p.CreatedAt).TotalDays)) : 0,
                ProjectsByStatus = projects.GroupBy(p => p.Status.ToString())
                    .ToDictionary(g => g.Key, g => g.Count()),
                ProjectsByPriority = projects.GroupBy(p => p.Priority.ToString())
                    .ToDictionary(g => g.Key, g => g.Count()),
                RecentProjects = projects.OrderByDescending(p => p.CreatedAt)
                    .Take(10)
                    .Select(p => new ProjectSummaryDto
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Status = p.Status.ToString(),
                        Priority = p.Priority.ToString(),
                        CreatedAt = p.CreatedAt,
                        CompletedAt = p.CompletedAt,
                        TaskCount = p.Tasks != null ? p.Tasks.Count : 0,
                        CompletedTasks = p.Tasks != null ? p.Tasks.Count(t => t.Status == TaskStatus.Completed) : 0
                    }).ToList(),
                ReportDate = DateTime.UtcNow
            };

            await LogReportGeneration("ProjectActivity", query, userId, userName, projects.Count, stopwatch.Elapsed);
            
            return summary;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating project activity report");
            throw;
        }
    }

    public async Task<PaginatedResult<TopItemDto>> GetTopItemsAsync(ReportQueryDto query, Guid userId, string userName)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            using var inventoryContext = await _crossDatabaseService.GetInventoryDbContextAsync();
            var itemsQuery = inventoryContext.Set<InventoryItem>().AsQueryable();

            // Apply filters
            if (query.CompanyId.HasValue)
            {
                itemsQuery = itemsQuery.Where(i => i.CompanyId == query.CompanyId.Value || i.OwnerCompanyId == query.CompanyId.Value);
            }

            if (!string.IsNullOrWhiteSpace(query.Category))
            {
                itemsQuery = itemsQuery.Where(i => i.Category == query.Category);
            }

            if (query.DateFrom.HasValue)
            {
                itemsQuery = itemsQuery.Where(i => i.CreatedAt >= query.DateFrom.Value);
            }

            if (query.DateTo.HasValue)
            {
                itemsQuery = itemsQuery.Where(i => i.CreatedAt <= query.DateTo.Value);
            }

            // Get total count before pagination
            var totalCount = await itemsQuery.CountAsync();

            // Apply sorting
            itemsQuery = ApplySorting(itemsQuery, query.SortBy, query.SortOrder);

            // Apply pagination
            var items = await itemsQuery
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(i => new TopItemDto
                {
                    Id = i.Id,
                    Name = i.Name,
                    SKU = i.SKU,
                    TotalQuantity = i.QuantityOnHand,
                    OrderCount = 0, // This would require joining with orders database
                    TotalValue = i.UnitPrice * i.QuantityOnHand,
                    AverageOrderValue = 0, // This would require joining with orders database
                    Category = i.Category,
                    IsActive = i.IsActive
                })
                .ToListAsync();

            var totalPages = (int)Math.Ceiling((double)totalCount / query.PageSize);

            var result = new PaginatedResult<TopItemDto>
            {
                Page = query.Page,
                PageSize = query.PageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                HasNextPage = query.Page < totalPages,
                HasPreviousPage = query.Page > 1,
                Items = items
            };

            await LogReportGeneration("TopItems", query, userId, userName, totalCount, stopwatch.Elapsed);
            
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating top items report");
            throw;
        }
    }

    public async Task<PaginatedResult<StockAgingDto>> GetStockAgingAsync(ReportQueryDto query, Guid userId, string userName)
    {
        var stopwatch = Stopwatch.StartNew();
        
        try
        {
            using var inventoryContext = await _crossDatabaseService.GetInventoryDbContextAsync();
            var itemsQuery = inventoryContext.Set<InventoryItem>().AsQueryable();

            // Apply filters
            if (query.CompanyId.HasValue)
            {
                itemsQuery = itemsQuery.Where(i => i.CompanyId == query.CompanyId.Value || i.OwnerCompanyId == query.CompanyId.Value);
            }

            if (!string.IsNullOrWhiteSpace(query.Category))
            {
                itemsQuery = itemsQuery.Where(i => i.Category == query.Category);
            }

            if (query.DateFrom.HasValue)
            {
                itemsQuery = itemsQuery.Where(i => i.CreatedAt >= query.DateFrom.Value);
            }

            if (query.DateTo.HasValue)
            {
                itemsQuery = itemsQuery.Where(i => i.CreatedAt <= query.DateTo.Value);
            }

            // Get total count before pagination
            var totalCount = await itemsQuery.CountAsync();

            // Apply sorting
            itemsQuery = ApplySorting(itemsQuery, query.SortBy, query.SortOrder);

            // Apply pagination and calculate aging
            var items = await itemsQuery
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .Select(i => new StockAgingDto
                {
                    Id = i.Id,
                    Name = i.Name,
                    SKU = i.SKU,
                    CurrentStock = i.QuantityOnHand,
                    DaysInStock = (int)(DateTime.UtcNow - i.CreatedAt).TotalDays,
                    AgingCategory = GetAgingCategory(i.CreatedAt),
                    StockValue = i.UnitPrice * i.QuantityOnHand,
                    LastMovementDate = i.UpdatedAt.HasValue ? i.UpdatedAt.Value : i.CreatedAt,
                    CompanyName = i.CompanyId.HasValue ? i.CompanyId.Value.ToString() : 
                                 i.OwnerCompanyId.HasValue ? i.OwnerCompanyId.Value.ToString() : "Unknown"
                })
                .ToListAsync();

            var totalPages = (int)Math.Ceiling((double)totalCount / query.PageSize);

            var result = new PaginatedResult<StockAgingDto>
            {
                Page = query.Page,
                PageSize = query.PageSize,
                TotalCount = totalCount,
                TotalPages = totalPages,
                HasNextPage = query.Page < totalPages,
                HasPreviousPage = query.Page > 1,
                Items = items
            };

            await LogReportGeneration("StockAging", query, userId, userName, totalCount, stopwatch.Elapsed);
            
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating stock aging report");
            throw;
        }
    }

    private async Task LogReportGeneration(string reportType, ReportQueryDto query, Guid userId, string userName, int resultCount, TimeSpan executionTime)
    {
        try
        {
            var reportLog = new ReportLog
            {
                Id = Guid.NewGuid(),
                ReportType = reportType,
                UserId = userId,
                UserName = userName,
                GeneratedAt = DateTime.UtcNow,
                QueryParameters = System.Text.Json.JsonSerializer.Serialize(query),
                ResultCount = resultCount,
                ExecutionTime = executionTime
            };

            await _context.ReportLogs.AddAsync(reportLog);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to log report generation");
        }
    }

    private IQueryable<InventoryItem> ApplySorting(IQueryable<InventoryItem> query, string? sortBy, string? sortOrder)
    {
        if (string.IsNullOrWhiteSpace(sortBy))
        {
            return query.OrderByDescending(i => i.QuantityOnHand);
        }

        var isDescending = sortOrder?.ToLower() == "desc";

        return sortBy.ToLower() switch
        {
            "name" => isDescending ? query.OrderByDescending(i => i.Name) : query.OrderBy(i => i.Name),
            "sku" => isDescending ? query.OrderByDescending(i => i.SKU) : query.OrderBy(i => i.SKU),
            "quantity" => isDescending ? query.OrderByDescending(i => i.QuantityOnHand) : query.OrderBy(i => i.QuantityOnHand),
            "value" => isDescending ? query.OrderByDescending(i => i.UnitPrice * i.QuantityOnHand) : query.OrderBy(i => i.UnitPrice * i.QuantityOnHand),
            "created" => isDescending ? query.OrderByDescending(i => i.CreatedAt) : query.OrderBy(i => i.CreatedAt),
            _ => query.OrderByDescending(i => i.QuantityOnHand)
        };
    }

    private string GetAgingCategory(DateTime createdDate)
    {
        var daysInStock = (DateTime.UtcNow - createdDate).TotalDays;
        
        return daysInStock switch
        {
            < 30 => "New",
            < 60 => "30-60 days",
            < 90 => "60-90 days",
            _ => "90+ days"
        };
    }
} 