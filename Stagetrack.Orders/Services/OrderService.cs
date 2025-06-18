using System;
using System.Security.Claims;
using System.Threading.Tasks;
using AutoMapper;
using Stagetrack.SharedKernel.DTOs;
using Stagetrack.SharedKernel.Interfaces;
using Stagetrack.SharedKernel.Models;
using Stagetrack.Orders.Data;

namespace Stagetrack.Orders.Services;

public interface IOrderService
{
    Task<OrderDto> CreateOrderAsync(CreateOrderDto createDto, Guid userId);
    Task<OrderDto?> GetOrderByIdAsync(Guid id, Guid? userCompanyId = null);
    Task<PaginatedResult<OrderDto>> GetPaginatedOrdersAsync(FilterOrdersQueryDto parameters, Guid? userCompanyId = null);
    Task<OrderDto> UpdateOrderStatusAsync(Guid orderId, UpdateOrderStatusDto updateDto, Guid userId);
    Task<bool> CancelOrderAsync(Guid orderId, Guid userId);
}

public class OrderService : IOrderService
{
    private readonly IRepository<Order> _orderRepository;
    private readonly IMapper _mapper;
    private readonly IInventoryService _inventoryService;

    public OrderService(IRepository<Order> orderRepository, IMapper mapper, IInventoryService inventoryService)
    {
        _orderRepository = orderRepository;
        _mapper = mapper;
        _inventoryService = inventoryService;
    }

    public async Task<OrderDto> CreateOrderAsync(CreateOrderDto createDto, Guid userId)
    {
        // Check if order number already exists
        if (await ((OrderRepository)_orderRepository).OrderNumberExistsAsync(createDto.OrderNumber))
        {
            throw new InvalidOperationException("Order number already exists");
        }

        // Validate order type
        if (!Enum.TryParse<OrderType>(createDto.Type, out var orderType))
        {
            throw new InvalidOperationException("Invalid order type");
        }

        // Validate inventory items exist
        foreach (var lineDto in createDto.OrderLines)
        {
            if (!await _inventoryService.InventoryItemExistsAsync(lineDto.InventoryItemId))
            {
                throw new InvalidOperationException($"Inventory item with ID {lineDto.InventoryItemId} does not exist or is not active");
            }
        }

        // Create order
        var order = new Order
        {
            Id = Guid.NewGuid(),
            OrderNumber = createDto.OrderNumber,
            Type = orderType,
            Status = OrderStatus.Pending,
            SourceCompanyId = createDto.SourceCompanyId,
            DestinationCompanyId = createDto.DestinationCompanyId,
            ExpectedArrivalDate = createDto.ExpectedArrivalDate,
            PlannedShipDate = createDto.PlannedShipDate,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            CreatedByUserId = userId,
            Barcode = createDto.Barcode,
            IsCancelled = false
        };

        // Create order lines
        foreach (var lineDto in createDto.OrderLines)
        {
            var orderLine = new OrderLine
            {
                Id = Guid.NewGuid(),
                OrderId = order.Id,
                InventoryItemId = lineDto.InventoryItemId,
                QuantityOrdered = lineDto.QuantityOrdered,
                QuantityProcessed = 0,
                StorageLocationId = lineDto.StorageLocationId
            };
            order.OrderLines.Add(orderLine);
        }

        // Add creation event
        var orderEvent = new OrderEvent
        {
            Id = Guid.NewGuid(),
            OrderId = order.Id,
            Timestamp = DateTime.UtcNow,
            Action = "Order Created",
            Note = $"Order {order.OrderNumber} created",
            UserId = userId
        };
        order.OrderEvents.Add(orderEvent);

        await _orderRepository.AddAsync(order);
        return _mapper.Map<OrderDto>(order);
    }

    public async Task<OrderDto?> GetOrderByIdAsync(Guid id, Guid? userCompanyId = null)
    {
        var order = await _orderRepository.GetByIdAsync(id);
        
        if (order == null || order.IsCancelled)
            return null;

        // Check if user has access to this order
        if (userCompanyId.HasValue)
        {
            if (order.SourceCompanyId != userCompanyId.Value && order.DestinationCompanyId != userCompanyId.Value)
                return null;
        }

        return _mapper.Map<OrderDto>(order);
    }

    public async Task<PaginatedResult<OrderDto>> GetPaginatedOrdersAsync(FilterOrdersQueryDto parameters, Guid? userCompanyId = null)
    {
        // If user has company restriction, filter by company
        if (userCompanyId.HasValue)
        {
            parameters.CompanyId = userCompanyId.Value;
        }

        var paginatedResult = await ((OrderRepository)_orderRepository).GetPaginatedAsync(parameters);
        
        var orderDtos = _mapper.Map<List<OrderDto>>(paginatedResult.Items);
        
        return new PaginatedResult<OrderDto>
        {
            Page = paginatedResult.Page,
            PageSize = paginatedResult.PageSize,
            TotalCount = paginatedResult.TotalCount,
            TotalPages = paginatedResult.TotalPages,
            HasNextPage = paginatedResult.HasNextPage,
            HasPreviousPage = paginatedResult.HasPreviousPage,
            Items = orderDtos
        };
    }

    public async Task<OrderDto> UpdateOrderStatusAsync(Guid orderId, UpdateOrderStatusDto updateDto, Guid userId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null || order.IsCancelled)
        {
            throw new InvalidOperationException("Order not found or already cancelled");
        }

        // Validate status transition
        if (!Enum.TryParse<OrderStatus>(updateDto.Status, out var newStatus))
        {
            throw new InvalidOperationException("Invalid order status");
        }

        if (!IsValidStatusTransition(order.Status, newStatus))
        {
            throw new InvalidOperationException($"Invalid status transition from {order.Status} to {newStatus}");
        }

        // Update order status
        var oldStatus = order.Status;
        order.Status = newStatus;
        order.UpdatedAt = DateTime.UtcNow;

        // Add status change event
        var orderEvent = new OrderEvent
        {
            Id = Guid.NewGuid(),
            OrderId = order.Id,
            Timestamp = DateTime.UtcNow,
            Action = $"Status Changed: {oldStatus} → {newStatus}",
            Note = updateDto.Note,
            UserId = userId
        };

        await ((OrderRepository)_orderRepository).AddOrderEventAsync(orderEvent);
        await _orderRepository.UpdateAsync(order);

        return _mapper.Map<OrderDto>(order);
    }

    public async Task<bool> CancelOrderAsync(Guid orderId, Guid userId)
    {
        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null || order.IsCancelled)
        {
            return false;
        }

        // Add cancellation event
        var orderEvent = new OrderEvent
        {
            Id = Guid.NewGuid(),
            OrderId = order.Id,
            Timestamp = DateTime.UtcNow,
            Action = "Order Cancelled",
            Note = "Order cancelled by user",
            UserId = userId
        };

        await ((OrderRepository)_orderRepository).AddOrderEventAsync(orderEvent);
        await _orderRepository.DeleteAsync(order);

        return true;
    }

    private bool IsValidStatusTransition(OrderStatus currentStatus, OrderStatus newStatus)
    {
        return newStatus switch
        {
            OrderStatus.Pending => currentStatus == OrderStatus.Pending,
            OrderStatus.Received => currentStatus == OrderStatus.Pending,
            OrderStatus.Picked => currentStatus == OrderStatus.Received,
            OrderStatus.Packed => currentStatus == OrderStatus.Picked,
            OrderStatus.Shipped => currentStatus == OrderStatus.Packed,
            OrderStatus.Cancelled => currentStatus != OrderStatus.Shipped,
            _ => false
        };
    }
} 