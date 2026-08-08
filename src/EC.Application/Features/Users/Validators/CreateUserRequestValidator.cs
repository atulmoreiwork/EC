using EC.Application.Features.Users.DTOs;
using FluentValidation;

namespace EC.Application.Features.Users.Validators;

public class CreateUserRequestValidator
    : AbstractValidator<CreateUserRequestDto>
{
    public CreateUserRequestValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.LastName)
            .NotEmpty();

        RuleFor(x => x.Email)
            .EmailAddress();

        RuleFor(x => x.Password)
            .MinimumLength(8);

        RuleFor(x => x.RoleId)
            .GreaterThan(0);
    }
}
