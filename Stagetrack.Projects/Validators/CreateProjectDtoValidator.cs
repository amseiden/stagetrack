using FluentValidation;
using Stagetrack.SharedKernel.DTOs;

namespace Stagetrack.Projects.Validators;

public class CreateProjectDtoValidator : AbstractValidator<CreateProjectDto>
{
    public CreateProjectDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Project name is required")
            .MaximumLength(200).WithMessage("Project name cannot exceed 200 characters");

        RuleFor(x => x.Description)
            .MaximumLength(1000).WithMessage("Description cannot exceed 1000 characters");

        RuleFor(x => x.EcosystemId)
            .NotEmpty().WithMessage("Ecosystem ID is required")
            .MaximumLength(50).WithMessage("Ecosystem ID cannot exceed 50 characters");

        RuleFor(x => x.SystemId)
            .NotEmpty().WithMessage("System ID is required")
            .MaximumLength(50).WithMessage("System ID cannot exceed 50 characters");
    }
} 