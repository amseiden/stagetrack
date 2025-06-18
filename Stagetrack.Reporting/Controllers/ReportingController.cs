using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stagetrack.SharedKernel.DTOs;
using Stagetrack.Reporting.Services;

namespace Stagetrack.Reporting.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,CompanyManager")]
public class ReportingController : ControllerBase
{
    private readonly IReportingService _reportingService;

    public ReportingController(IReportingService reportingService)
    {
        _reportingService = reportingService;
    }

    /// <summary>
    /// Get inventory summary report with key metrics and statistics
    /// </summary>
    /// <param name="companyId">Filter by company ID</param>
    /// <param name="dateFrom">Filter from date</param>
    /// <param name="dateTo">Filter to date</param>
    /// <returns>Inventory summary with totals, categories, and stock levels</returns>
    [HttpGet("inventory-summary")]
    public async Task<ActionResult<ApiResponse<InventorySummaryDto>>> GetInventorySummary(
        [FromQuery] Guid? companyId = null,
        [FromQuery] DateTime? dateFrom = null,
        [FromQuery] DateTime? dateTo = null)
    {
        try
        {
            ValidateDateRange(dateFrom, dateTo);

            var query = new ReportQueryDto
            {
                CompanyId = companyId,
                DateFrom = dateFrom,
                DateTo = dateTo
            };

            var userId = GetCurrentUserId();
            var userName = GetCurrentUserName();
            var result = await _reportingService.GetInventorySummaryAsync(query, userId, userName);

            return Ok(new ApiResponse<InventorySummaryDto>
            {
                Success = true,
                Data = result
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiResponse<InventorySummaryDto>
            {
                Success = false,
                Message = ex.Message
            });
        }
    }

    /// <summary>
    /// Get orders summary report with status breakdown and metrics
    /// </summary>
    /// <param name="companyId">Filter by company ID</param>
    /// <param name="dateFrom">Filter from date</param>
    /// <param name="dateTo">Filter to date</param>
    /// <returns>Orders summary with status counts and type breakdown</returns>
    [HttpGet("orders-summary")]
    public async Task<ActionResult<ApiResponse<OrderStatusDto>>> GetOrdersSummary(
        [FromQuery] Guid? companyId = null,
        [FromQuery] DateTime? dateFrom = null,
        [FromQuery] DateTime? dateTo = null)
    {
        try
        {
            ValidateDateRange(dateFrom, dateTo);

            var query = new ReportQueryDto
            {
                CompanyId = companyId,
                DateFrom = dateFrom,
                DateTo = dateTo
            };

            var userId = GetCurrentUserId();
            var userName = GetCurrentUserName();
            var result = await _reportingService.GetOrdersSummaryAsync(query, userId, userName);

            return Ok(new ApiResponse<OrderStatusDto>
            {
                Success = true,
                Data = result
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiResponse<OrderStatusDto>
            {
                Success = false,
                Message = ex.Message
            });
        }
    }

    /// <summary>
    /// Get project activity report with project status and recent activity
    /// </summary>
    /// <param name="companyId">Filter by company ID</param>
    /// <param name="dateFrom">Filter from date</param>
    /// <param name="dateTo">Filter to date</param>
    /// <returns>Project activity summary with status breakdown and recent projects</returns>
    [HttpGet("project-activity")]
    public async Task<ActionResult<ApiResponse<ProjectActivityDto>>> GetProjectActivity(
        [FromQuery] Guid? companyId = null,
        [FromQuery] DateTime? dateFrom = null,
        [FromQuery] DateTime? dateTo = null)
    {
        try
        {
            ValidateDateRange(dateFrom, dateTo);

            var query = new ReportQueryDto
            {
                CompanyId = companyId,
                DateFrom = dateFrom,
                DateTo = dateTo
            };

            var userId = GetCurrentUserId();
            var userName = GetCurrentUserName();
            var result = await _reportingService.GetProjectActivityAsync(query, userId, userName);

            return Ok(new ApiResponse<ProjectActivityDto>
            {
                Success = true,
                Data = result
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiResponse<ProjectActivityDto>
            {
                Success = false,
                Message = ex.Message
            });
        }
    }

    /// <summary>
    /// Get top performing inventory items with pagination and filtering
    /// </summary>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 50, max: 500)</param>
    /// <param name="companyId">Filter by company ID</param>
    /// <param name="category">Filter by category</param>
    /// <param name="dateFrom">Filter from date</param>
    /// <param name="dateTo">Filter to date</param>
    /// <param name="sortBy">Sort field (name, sku, quantity, value, created)</param>
    /// <param name="sortOrder">Sort order (asc, desc)</param>
    /// <returns>Paginated list of top performing inventory items</returns>
    [HttpGet("top-items")]
    public async Task<ActionResult<ApiResponse<PaginatedResult<TopItemDto>>>> GetTopItems(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        [FromQuery] Guid? companyId = null,
        [FromQuery] string? category = null,
        [FromQuery] DateTime? dateFrom = null,
        [FromQuery] DateTime? dateTo = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortOrder = null)
    {
        try
        {
            ValidateDateRange(dateFrom, dateTo);
            ValidateSorting(sortBy, sortOrder);

            var query = new ReportQueryDto
            {
                Page = page,
                PageSize = pageSize,
                CompanyId = companyId,
                Category = category,
                DateFrom = dateFrom,
                DateTo = dateTo,
                SortBy = sortBy,
                SortOrder = sortOrder
            };

            var userId = GetCurrentUserId();
            var userName = GetCurrentUserName();
            var result = await _reportingService.GetTopItemsAsync(query, userId, userName);

            return Ok(new ApiResponse<PaginatedResult<TopItemDto>>
            {
                Success = true,
                Data = result
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiResponse<PaginatedResult<TopItemDto>>
            {
                Success = false,
                Message = ex.Message
            });
        }
    }

    /// <summary>
    /// Get stock aging report to identify slow-moving inventory
    /// </summary>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Page size (default: 50, max: 500)</param>
    /// <param name="companyId">Filter by company ID</param>
    /// <param name="category">Filter by category</param>
    /// <param name="dateFrom">Filter from date</param>
    /// <param name="dateTo">Filter to date</param>
    /// <param name="sortBy">Sort field (name, sku, quantity, value, created)</param>
    /// <param name="sortOrder">Sort order (asc, desc)</param>
    /// <returns>Paginated list of inventory items with aging analysis</returns>
    [HttpGet("stock-aging")]
    public async Task<ActionResult<ApiResponse<PaginatedResult<StockAgingDto>>>> GetStockAging(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        [FromQuery] Guid? companyId = null,
        [FromQuery] string? category = null,
        [FromQuery] DateTime? dateFrom = null,
        [FromQuery] DateTime? dateTo = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] string? sortOrder = null)
    {
        try
        {
            ValidateDateRange(dateFrom, dateTo);
            ValidateSorting(sortBy, sortOrder);

            var query = new ReportQueryDto
            {
                Page = page,
                PageSize = pageSize,
                CompanyId = companyId,
                Category = category,
                DateFrom = dateFrom,
                DateTo = dateTo,
                SortBy = sortBy,
                SortOrder = sortOrder
            };

            var userId = GetCurrentUserId();
            var userName = GetCurrentUserName();
            var result = await _reportingService.GetStockAgingAsync(query, userId, userName);

            return Ok(new ApiResponse<PaginatedResult<StockAgingDto>>
            {
                Success = true,
                Data = result
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new ApiResponse<PaginatedResult<StockAgingDto>>
            {
                Success = false,
                Message = ex.Message
            });
        }
    }

    private Guid GetCurrentUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var userId))
        {
            throw new UnauthorizedAccessException("Invalid user token");
        }
        return userId;
    }

    private string GetCurrentUserName()
    {
        var userNameClaim = User.FindFirst(ClaimTypes.Name);
        return userNameClaim?.Value ?? "Unknown User";
    }

    private void ValidateDateRange(DateTime? dateFrom, DateTime? dateTo)
    {
        if (dateFrom.HasValue && dateTo.HasValue && dateFrom > dateTo)
        {
            throw new ArgumentException("DateFrom cannot be later than DateTo");
        }

        if (dateFrom.HasValue && dateFrom.Value > DateTime.UtcNow)
        {
            throw new ArgumentException("DateFrom cannot be in the future");
        }

        if (dateTo.HasValue && dateTo.Value > DateTime.UtcNow)
        {
            throw new ArgumentException("DateTo cannot be in the future");
        }
    }

    private void ValidateSorting(string? sortBy, string? sortOrder)
    {
        if (!string.IsNullOrWhiteSpace(sortBy))
        {
            var validSortFields = new[] { "name", "sku", "quantity", "value", "created" };
            if (!validSortFields.Contains(sortBy.ToLower()))
            {
                throw new ArgumentException($"Invalid sort field. Valid options: {string.Join(", ", validSortFields)}");
            }
        }

        if (!string.IsNullOrWhiteSpace(sortOrder))
        {
            var validSortOrders = new[] { "asc", "desc" };
            if (!validSortOrders.Contains(sortOrder.ToLower()))
            {
                throw new ArgumentException("Invalid sort order. Valid options: asc, desc");
            }
        }
    }
} 