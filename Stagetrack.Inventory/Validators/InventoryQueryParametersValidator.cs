using FluentValidation;
using Stagetrack.SharedKernel.DTOs;

namespace Stagetrack.Inventory.Validators;

public class InventoryQueryParametersValidator : AbstractValidator<InventoryQueryParameters>
{
    public InventoryQueryParametersValidator()
    {
        RuleFor(x => x.Page)
            .GreaterThan(0).WithMessage("Page must be greater than 0");

        RuleFor(x => x.PageSize)
            .GreaterThan(0).WithMessage("Page size must be greater than 0")
            .LessThanOrEqualTo(100).WithMessage("Page size cannot exceed 100");

        RuleFor(x => x.Sku)
            .MaximumLength(100).When(x => !string.IsNullOrWhiteSpace(x.Sku))
            .WithMessage("SKU search term cannot exceed 100 characters");

        RuleFor(x => x.Name)
            .MaximumLength(200).When(x => !string.IsNullOrWhiteSpace(x.Name))
            .WithMessage("Name search term cannot exceed 200 characters");
    }
} 