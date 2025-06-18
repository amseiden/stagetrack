using FluentValidation;
using Stagetrack.SharedKernel.DTOs;

namespace Stagetrack.Inventory.Validators;

public class CreateInventoryItemDtoValidator : AbstractValidator<CreateInventoryItemDto>
{
    public CreateInventoryItemDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(200).WithMessage("Name cannot exceed 200 characters");

        RuleFor(x => x.SKU)
            .NotEmpty().WithMessage("SKU is required")
            .MaximumLength(100).WithMessage("SKU cannot exceed 100 characters");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters");

        RuleFor(x => x.LengthMm)
            .GreaterThan(0).WithMessage("Length must be greater than 0");

        RuleFor(x => x.WidthMm)
            .GreaterThan(0).WithMessage("Width must be greater than 0");

        RuleFor(x => x.HeightMm)
            .GreaterThan(0).WithMessage("Height must be greater than 0");

        RuleFor(x => x.WeightKg)
            .GreaterThan(0).WithMessage("Weight must be greater than 0");

        RuleFor(x => x.StorageTemperatureMinC)
            .LessThan(x => x.StorageTemperatureMaxC)
            .When(x => x.StorageTemperatureMinC.HasValue && x.StorageTemperatureMaxC.HasValue)
            .WithMessage("Minimum temperature must be less than maximum temperature");

        RuleFor(x => x.BatchNumber)
            .MaximumLength(100).WithMessage("Batch number cannot exceed 100 characters");

        RuleFor(x => x.SerialNumber)
            .MaximumLength(100).WithMessage("Serial number cannot exceed 100 characters");

        RuleFor(x => x.HandlingInstructions)
            .MaximumLength(500).WithMessage("Handling instructions cannot exceed 500 characters");

        RuleFor(x => x.PalletType)
            .MaximumLength(50).WithMessage("Pallet type cannot exceed 50 characters");

        RuleFor(x => x.MaxStackingHeightMm)
            .GreaterThan(0).When(x => x.MaxStackingHeightMm.HasValue)
            .WithMessage("Max stacking height must be greater than 0");

        RuleFor(x => x.Barcode)
            .MaximumLength(100).WithMessage("Barcode cannot exceed 100 characters");

        RuleFor(x => x.RfidTag)
            .MaximumLength(100).WithMessage("RFID tag cannot exceed 100 characters");
    }
} 