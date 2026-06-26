using FluentValidation;

namespace Maza.Application.Common.Validation;

public sealed class PhoneNumberValidator : AbstractValidator<string>
{
    public PhoneNumberValidator()
    {
        RuleFor(phone => phone)
            .NotEmpty()
            .MinimumLength(9)
            .MaximumLength(20);
    }
}

