using beven.wedding.functions.Infrastructure;
using FluentValidation;

namespace beven.wedding.functions.Domain.Safeguard;

public class SafeguardResponseValidator: AbstractValidator<SafeguardResponse>
{
    public SafeguardResponseValidator()
    {
        RuleFor(static s => s.Data)
            .NotEmpty()
            .WithMessage("Safeguard cannot be a empty string")
            .Matches(BevenConstants.OnlyAlphanumericCharactersRegex)
            .WithMessage("Safeguard may only contain alphanumeric characters");
    }
}