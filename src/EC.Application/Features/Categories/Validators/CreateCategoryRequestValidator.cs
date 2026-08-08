using EC.Application.Features.Categories.DTOs;
using FluentValidation;

namespace EC.Application.Features.Categories.Validators;

public class CreateCategoryRequestValidator
    : AbstractValidator<CreateCategoryRequestDto>
{
    public CreateCategoryRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.Description)
            .MaximumLength(500);
    }
}
