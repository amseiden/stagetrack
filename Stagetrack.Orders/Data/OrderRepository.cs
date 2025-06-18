using Microsoft.EntityFrameworkCore;
using Stagetrack.SharedKernel.DTOs;
using Stagetrack.SharedKernel.Interfaces;
using Stagetrack.SharedKernel.Models;

namespace Stagetrack.Orders.Data;

public class OrderRepository(OrdersDbContext context) : IRepository<Order>
{
    private readonly OrdersDbContext _context = context;

    public async System.Threading.Tasks.Task<Order?> GetByIdAsync(Guid id)
    {
        return await _context.Orders
            .Include(o => o.OrderLines)
            .Include(o => o.OrderEvents)
            .FirstOrDefaultAsync(o => o.Id == id);
    }

    public async System.Threading.Tasks.Task<IEnumerable<Order>> GetAllAsync()
    {
        return await _context.Orders
            .Include(o => o.OrderLines)
            .Include(o => o.OrderEvents)
            .Where(o => !o.IsCancelled)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }

    public async System.Threading.Tasks.Task<Order> AddAsync(Order entity)
    {
        await _context.Orders.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async System.Threading.Tasks.Task UpdateAsync(Order entity)
    {
        _context.Orders.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async System.Threading.Tasks.Task DeleteAsync(Order entity)
    {
        // Soft delete
        entity.IsCancelled = true;
        entity.Status = OrderStatus.Cancelled;
        entity.UpdatedAt = DateTime.UtcNow;
        await UpdateAsync(entity);
    }

    public async System.Threading.Tasks.Task<bool> ExistsAsync(Guid id)
    {
        return await _context.Orders.AnyAsync(o => o.Id == id && !o.IsCancelled);
    }

    public async System.Threading.Tasks.Task<bool> OrderNumberExistsAsync(string orderNumber)
    {
        return await _context.Orders.AnyAsync(o => o.OrderNumber == orderNumber);
    }

    public async System.Threading.Tasks.Task<PaginatedResult<Order>> GetPaginatedAsync(FilterOrdersQueryDto parameters)
    {
        var query = _context.Orders
            .Include(o => o.OrderLines)
            .Include(o => o.OrderEvents)
            .AsQueryable();

        // Apply filters
        if (!string.IsNullOrWhiteSpace(parameters.Type) && 
            Enum.TryParse<OrderType>(parameters.Type, out var orderType))
        {
            query = query.Where(o => o.Type == orderType);
        }

        if (!string.IsNullOrWhiteSpace(parameters.Status) && 
            Enum.TryParse<OrderStatus>(parameters.Status, out var orderStatus))
        {
            query = query.Where(o => o.Status == orderStatus);
        }

        if (parameters.CompanyId.HasValue)
        {
            query = query.Where(o => o.SourceCompanyId == parameters.CompanyId.Value || 
                                   o.DestinationCompanyId == parameters.CompanyId.Value);
        }

        if (parameters.DateFrom.HasValue)
        {
            query = query.Where(o => o.CreatedAt >= parameters.DateFrom.Value);
        }

        if (parameters.DateTo.HasValue)
        {
            query = query.Where(o => o.CreatedAt <= parameters.DateTo.Value);
        }

        if (parameters.IsCancelled.HasValue)
        {
            query = query.Where(o => o.IsCancelled == parameters.IsCancelled.Value);
        }

        // Get total count before pagination
        var totalCount = await query.CountAsync();

        // Apply pagination and ordering
        var items = await query
            .OrderByDescending(o => o.CreatedAt)
            .Skip((parameters.Page - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .ToListAsync();

        // Calculate pagination metadata
        var totalPages = (int)Math.Ceiling((double)totalCount / parameters.PageSize);

        return new PaginatedResult<Order>
        {
            Page = parameters.Page,
            PageSize = parameters.PageSize,
            TotalCount = totalCount,
            TotalPages = totalPages,
            HasNextPage = parameters.Page < totalPages,
            HasPreviousPage = parameters.Page > 1,
            Items = items
        };
    }

    public async System.Threading.Tasks.Task AddOrderEventAsync(OrderEvent orderEvent)
    {
        await _context.OrderEvents.AddAsync(orderEvent);
        await _context.SaveChangesAsync();
    }

    public async System.Threading.Tasks.Task<IEnumerable<Order>> GetOrdersByCompanyAsync(Guid companyId)
    {
        return await _context.Orders
            .Include(o => o.OrderLines)
            .Include(o => o.OrderEvents)
            .Where(o => (o.SourceCompanyId == companyId || o.DestinationCompanyId == companyId) && !o.IsCancelled)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }
} 