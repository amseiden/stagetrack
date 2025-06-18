using System;
using System.Threading.Tasks;

namespace Stagetrack.Orders.Services;

public interface IInventoryService
{
    Task<bool> InventoryItemExistsAsync(Guid inventoryItemId);
} 