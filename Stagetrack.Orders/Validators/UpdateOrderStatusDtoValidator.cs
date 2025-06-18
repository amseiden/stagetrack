using FluentValidation;
using Stagetrack.SharedKernel.DTOs;

namespace Stagetrack.Orders.Validators;

public class UpdateOrderStatusDtoValidator : AbstractValidator<UpdateOrderStatusDto>
{
    public UpdateOrderStatusDtoValidator()
    {
        RuleFor(x => x.Status)
            .NotEmpty().WithMessage("Status is required")
            .Must(status => System.Enum.TryParse<Stagetrack.SharedKernel.Models.OrderStatus>(status, out _))
            .WithMessage("Invalid order status. Must be one of: Pending, Received, Picked, Packed, Shipped, Cancelled");

        RuleFor(x => x.Note)
            .MaximumLength(500).When(x => !string.IsNullOrWhiteSpace(x.Note))
            .WithMessage("Note cannot exceed 500 characters");
    }
} 