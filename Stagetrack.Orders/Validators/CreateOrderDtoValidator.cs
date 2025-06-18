using FluentValidation;
using Stagetrack.SharedKernel.DTOs;
using Stagetrack.Orders.Services;

namespace Stagetrack.Orders.Validators;

public class CreateOrderDtoValidator : AbstractValidator<CreateOrderDto>
{
    public CreateOrderDtoValidator(IInventoryService inventoryService)
    {
        RuleFor(x => x.OrderNumber)
            .NotEmpty().WithMessage("Order number is required")
            .MaximumLength(50).WithMessage("Order number cannot exceed 50 characters");

        RuleFor(x => x.Type)
            .NotEmpty().WithMessage("Order type is required")
            .Must(type => System.Enum.TryParse<Stagetrack.SharedKernel.Models.OrderType>(type, out _))
            .WithMessage("Invalid order type. Must be 'Inbound' or 'Outbound'");

        RuleFor(x => x.OrderLines)
            .NotEmpty().WithMessage("Order must have at least one line item")
            .Must(lines => lines.Count > 0).WithMessage("Order must have at least one line item");

        RuleFor(x => x.Barcode)
            .MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.Barcode))
            .WithMessage("Barcode cannot exceed 100 characters");

        RuleForEach(x => x.OrderLines).SetValidator(new CreateOrderLineDtoValidator(inventoryService));
    }
}

public class CreateOrderLineDtoValidator : AbstractValidator<CreateOrderLineDto>
{
    public CreateOrderLineDtoValidator(IInventoryService inventoryService)
    {
        RuleFor(x => x.InventoryItemId)
            .NotEmpty().WithMessage("Inventory item ID is required")
            .MustAsync(async (inventoryItemId, cancellation) =>
            {
                if (inventoryItemId == Guid.Empty) return false;
                return await inventoryService.InventoryItemExistsAsync(inventoryItemId);
            }).WithMessage("Inventory item does not exist or is not active");

        RuleFor(x => x.QuantityOrdered)
            .GreaterThan(0).WithMessage("Quantity ordered must be greater than 0");
    }
} 