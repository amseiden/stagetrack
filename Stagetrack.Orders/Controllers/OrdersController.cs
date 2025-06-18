using System;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stagetrack.SharedKernel.DTOs;
using Stagetrack.Orders.Services;

namespace Stagetrack.Orders.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Employee")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> CreateOrder(CreateOrderDto createDto)
    {
        try
        {
            var userId = GetCurrentUserId();
            var order = await _orderService.CreateOrderAsync(createDto, userId);
            
            return CreatedAtAction(nameof(GetById), new { id = order.Id }, new ApiResponse<OrderDto>
            {
                Success = true,
                Data = order,
                Message = "Order created successfully"
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ApiResponse<OrderDto>
            {
                Success = false,
                Message = ex.Message
            });
        }
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PaginatedResult<OrderDto>>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        [FromQuery] string? type = null,
        [FromQuery] string? status = null,
        [FromQuery] Guid? companyId = null,
        [FromQuery] DateTime? dateFrom = null,
        [FromQuery] DateTime? dateTo = null,
        [FromQuery] bool? isCancelled = null)
    {
        var parameters = new FilterOrdersQueryDto
        {
            Page = page,
            PageSize = pageSize,
            Type = type,
            Status = status,
            CompanyId = companyId,
            DateFrom = dateFrom,
            DateTo = dateTo,
            IsCancelled = isCancelled
        };

        var userCompanyId = GetCurrentUserCompanyId();
        var result = await _orderService.GetPaginatedOrdersAsync(parameters, userCompanyId);
        
        return Ok(new ApiResponse<PaginatedResult<OrderDto>>
        {
            Success = true,
            Data = result
        });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> GetById(Guid id)
    {
        var userCompanyId = GetCurrentUserCompanyId();
        var order = await _orderService.GetOrderByIdAsync(id, userCompanyId);
        
        if (order == null)
        {
            return NotFound(new ApiResponse<OrderDto>
            {
                Success = false,
                Message = "Order not found"
            });
        }

        return Ok(new ApiResponse<OrderDto>
        {
            Success = true,
            Data = order
        });
    }

    [HttpPut("{id}/status")]
    [Authorize(Roles = "Admin,Employee")]
    public async Task<ActionResult<ApiResponse<OrderDto>>> UpdateStatus(Guid id, UpdateOrderStatusDto updateDto)
    {
        try
        {
            var userId = GetCurrentUserId();
            var order = await _orderService.UpdateOrderStatusAsync(id, updateDto, userId);
            
            return Ok(new ApiResponse<OrderDto>
            {
                Success = true,
                Data = order,
                Message = "Order status updated successfully"
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ApiResponse<OrderDto>
            {
                Success = false,
                Message = ex.Message
            });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Employee")]
    public async Task<ActionResult<ApiResponse<object>>> CancelOrder(Guid id)
    {
        var userId = GetCurrentUserId();
        var success = await _orderService.CancelOrderAsync(id, userId);
        
        if (!success)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Order not found or already cancelled"
            });
        }

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Order cancelled successfully"
        });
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

    private Guid? GetCurrentUserCompanyId()
    {
        // In a real application, you would get this from the user's profile
        // For now, we'll return null to allow access to all orders
        // You can implement company-based filtering by storing company ID in claims
        return null;
    }
} 