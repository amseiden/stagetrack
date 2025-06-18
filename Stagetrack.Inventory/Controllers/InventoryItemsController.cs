using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Stagetrack.Inventory.Data;
using Stagetrack.SharedKernel.DTOs;
using Stagetrack.SharedKernel.Interfaces;
using Stagetrack.SharedKernel.Models;

namespace Stagetrack.Inventory.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryItemsController : ControllerBase
{
    private readonly IRepository<InventoryItem> _repository;
    private readonly IMapper _mapper;

    public InventoryItemsController(IRepository<InventoryItem> repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PaginatedResult<InventoryItemDto>>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        [FromQuery] Guid? companyId = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? sku = null,
        [FromQuery] string? name = null)
    {
        // Create query parameters
        var parameters = new InventoryQueryParameters
        {
            Page = page,
            PageSize = pageSize,
            CompanyId = companyId,
            IsActive = isActive,
            Sku = sku,
            Name = name
        };

        // Get paginated results
        var paginatedResult = await ((InventoryRepository)_repository).GetPaginatedAsync(parameters);
        
        // Map to DTOs
        var itemDtos = _mapper.Map<List<InventoryItemDto>>(paginatedResult.Items);
        
        var result = new PaginatedResult<InventoryItemDto>
        {
            Page = paginatedResult.Page,
            PageSize = paginatedResult.PageSize,
            TotalCount = paginatedResult.TotalCount,
            TotalPages = paginatedResult.TotalPages,
            HasNextPage = paginatedResult.HasNextPage,
            HasPreviousPage = paginatedResult.HasPreviousPage,
            Items = itemDtos
        };
        
        return Ok(new ApiResponse<PaginatedResult<InventoryItemDto>>
        {
            Success = true,
            Data = result
        });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<InventoryItemDto>>> GetById(Guid id)
    {
        var item = await _repository.GetByIdAsync(id);
        if (item == null || !item.IsActive)
        {
            return NotFound(new ApiResponse<InventoryItemDto>
            {
                Success = false,
                Message = "Inventory item not found"
            });
        }

        var itemDto = _mapper.Map<InventoryItemDto>(item);
        return Ok(new ApiResponse<InventoryItemDto>
        {
            Success = true,
            Data = itemDto
        });
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<InventoryItemDto>>> Create(CreateInventoryItemDto createDto)
    {
        // Check if SKU already exists
        if (await ((InventoryRepository)_repository).SkuExistsAsync(createDto.SKU))
        {
            return BadRequest(new ApiResponse<InventoryItemDto>
            {
                Success = false,
                Message = "SKU already exists"
            });
        }

        var item = _mapper.Map<InventoryItem>(createDto);
        item.Id = Guid.NewGuid();
        item.CreatedAt = DateTime.UtcNow;
        item.IsActive = true;

        await _repository.AddAsync(item);
        var itemDto = _mapper.Map<InventoryItemDto>(item);

        return CreatedAtAction(nameof(GetById), new { id = item.Id }, new ApiResponse<InventoryItemDto>
        {
            Success = true,
            Data = itemDto,
            Message = "Inventory item created successfully"
        });
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<InventoryItemDto>>> Update(Guid id, UpdateInventoryItemDto updateDto)
    {
        var item = await _repository.GetByIdAsync(id);
        if (item == null || !item.IsActive)
        {
            return NotFound(new ApiResponse<InventoryItemDto>
            {
                Success = false,
                Message = "Inventory item not found"
            });
        }

        // Update properties
        item.Name = updateDto.Name;
        item.Description = updateDto.Description;
        item.LengthMm = updateDto.LengthMm;
        item.WidthMm = updateDto.WidthMm;
        item.HeightMm = updateDto.HeightMm;
        item.WeightKg = updateDto.WeightKg;
        item.StorageTemperatureMinC = updateDto.StorageTemperatureMinC;
        item.StorageTemperatureMaxC = updateDto.StorageTemperatureMaxC;
        item.ExpirationDate = updateDto.ExpirationDate;
        item.ExitDate = updateDto.ExitDate;
        item.BatchNumber = updateDto.BatchNumber;
        item.SerialNumber = updateDto.SerialNumber;
        item.HandlingInstructions = updateDto.HandlingInstructions;
        item.PalletType = updateDto.PalletType;
        item.MaxStackingHeightMm = updateDto.MaxStackingHeightMm;
        item.Barcode = updateDto.Barcode;
        item.RfidTag = updateDto.RfidTag;
        item.OwnerCompanyId = updateDto.OwnerCompanyId;
        item.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(item);
        var itemDto = _mapper.Map<InventoryItemDto>(item);

        return Ok(new ApiResponse<InventoryItemDto>
        {
            Success = true,
            Data = itemDto,
            Message = "Inventory item updated successfully"
        });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(Guid id)
    {
        var item = await _repository.GetByIdAsync(id);
        if (item == null || !item.IsActive)
        {
            return NotFound(new ApiResponse<object>
            {
                Success = false,
                Message = "Inventory item not found"
            });
        }

        await _repository.DeleteAsync(item);

        return Ok(new ApiResponse<object>
        {
            Success = true,
            Message = "Inventory item deleted successfully"
        });
    }
} 