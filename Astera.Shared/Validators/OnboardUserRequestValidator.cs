using Astera.Shared.DTOs.Requests;
using FluentValidation;

namespace Astera.Shared.Validators;

public sealed class OnboardUserRequestValidator : AbstractValidator<OnboardUserRequest>
{
    public OnboardUserRequestValidator()
    {
        RuleFor(x => x.UserName).NotEmpty().MinimumLength(3).MaximumLength(25);
        RuleFor(x => x.PhoneNumber).NotEmpty().Matches(@"^(\+964)[0-9]{10}$");
    }
}
