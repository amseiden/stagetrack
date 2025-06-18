using Microsoft.EntityFrameworkCore;
using Stagetrack.SharedKernel.DTOs;
using Stagetrack.SharedKernel.Interfaces;
using Stagetrack.SharedKernel.Models;

namespace Stagetrack.Inventory.Data;

public class InventoryRepository(InventoryDbContext context) : IRepository<InventoryItem>
{
    private readonly InventoryDbContext _context = context;

    public async System.Threading.Tasks.Task<InventoryItem?> GetByIdAsync(Guid id)
    {
        return await _context.InventoryItems.FindAsync(id);
    }

    public async System.Threading.Tasks.Task<IEnumerable<InventoryItem>> GetAllAsync()
    {
        return await _context.InventoryItems
            .Where(i => i.IsActive)
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();
    }

    public async System.Threading.Tasks.Task<InventoryItem> AddAsync(InventoryItem entity)
    {
        await _context.InventoryItems.AddAsync(entity);
        await _context.SaveChangesAsync();
        return entity;
    }

    public async System.Threading.Tasks.Task UpdateAsync(InventoryItem entity)
    {
        _context.InventoryItems.Update(entity);
        await _context.SaveChangesAsync();
    }

    public async System.Threading.Tasks.Task DeleteAsync(InventoryItem entity)
    {
        // Soft delete
        entity.IsActive = false;
        entity.UpdatedAt = DateTime.UtcNow;
        await UpdateAsync(entity);
    }

    public async System.Threading.Tasks.Task<bool> ExistsAsync(Guid id)
    {
        return await _context.InventoryItems.AnyAsync(i => i.Id == id && i.IsActive);
    }

    public async System.Threading.Tasks.Task<bool> SkuExistsAsync(string sku)
    {
        return await _context.InventoryItems.AnyAsync(i => i.SKU == sku);
    }

    public async System.Threading.Tasks.Task<IEnumerable<InventoryItem>> SearchAsync(string? sku = null, string? name = null, bool? isActive = null)
    {
        var query = _context.InventoryItems.AsQueryable();

        if (!string.IsNullOrWhiteSpace(sku))
        {
            query = query.Where(i => i.SKU.Contains(sku));
        }

        if (!string.IsNullOrWhiteSpace(name))
        {
            query = query.Where(i => i.Name.Contains(name));
        }

        if (isActive.HasValue)
        {
            query = query.Where(i => i.IsActive == isActive.Value);
        }

        return await query
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();
    }

    public async System.Threading.Tasks.Task<IEnumerable<InventoryItem>> GetByExpirationDateAsync(DateTime? fromDate = null, DateTime? toDate = null)
    {
        var query = _context.InventoryItems.Where(i => i.ExpirationDate.HasValue);

        if (fromDate.HasValue)
        {
            query = query.Where(i => i.ExpirationDate >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            query = query.Where(i => i.ExpirationDate <= toDate.Value);
        }

        return await query
            .OrderBy(i => i.ExpirationDate)
            .ToListAsync();
    }

    public async System.Threading.Tasks.Task<PaginatedResult<InventoryItem>> GetPaginatedAsync(InventoryQueryParameters parameters)
    {
        var query = _context.InventoryItems.AsQueryable();

        // Apply filters
        if (parameters.CompanyId.HasValue)
        {
            query = query.Where(i => i.OwnerCompanyId == parameters.CompanyId.Value);
        }

        if (parameters.IsActive.HasValue)
        {
            query = query.Where(i => i.IsActive == parameters.IsActive.Value);
        }

        if (!string.IsNullOrWhiteSpace(parameters.Sku))
        {
            query = query.Where(i => i.SKU.Contains(parameters.Sku));
        }

        if (!string.IsNullOrWhiteSpace(parameters.Name))
        {
            query = query.Where(i => i.Name.Contains(parameters.Name));
        }

        // Get total count before pagination
        var totalCount = await query.CountAsync();

        // Apply pagination
        var items = await query
            .OrderByDescending(i => i.CreatedAt)
            .Skip((parameters.Page - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .ToListAsync();

        // Calculate pagination metadata
        var totalPages = (int)Math.Ceiling((double)totalCount / parameters.PageSize);

        return new PaginatedResult<InventoryItem>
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
}