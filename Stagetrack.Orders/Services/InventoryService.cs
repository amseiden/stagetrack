using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Stagetrack.Orders.Data;
using Stagetrack.SharedKernel.Models;

namespace Stagetrack.Orders.Services;

public class InventoryService : IInventoryService
{
    private readonly OrdersDbContext _context;

    public InventoryService(OrdersDbContext context)
    {
        _context = context;
    }

    public async Task<bool> InventoryItemExistsAsync(Guid inventoryItemId)
    {
        try
        {
            // Check if the inventory item exists in our local context
            // This will work if the InventoryItem table exists in the same database
            return await _context.Set<InventoryItem>()
                .AnyAsync(i => i.Id == inventoryItemId && i.IsActive);
        }
        catch
        {
            // If the table doesn't exist or there's any other issue, return false
            // This prevents the application from crashing
            return false;
        }
    }
} 