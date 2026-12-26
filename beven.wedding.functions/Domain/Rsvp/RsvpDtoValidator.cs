using beven.wedding.functions.Infrastructure;
using FluentValidation;

namespace beven.wedding.functions.Domain.Rsvp;

public class RsvpDtoValidator : AbstractValidator<RsvpDto>
{
    public RsvpDtoValidator()
    {
        RuleForEach(static r => r.Responses).SetValidator(new RsvpDataValidator());
    }
}

public class RsvpDataValidator : AbstractValidator<RsvpData>
{
    public RsvpDataValidator()
    {
        RuleFor(static d => d.FirstName).NotEmpty();
        RuleFor(static d => d.GroupAlias).NotEmpty();

        RuleFor(static d => d.WeddingEvent)
            .NotEmpty()
            .IsInEnum();

        RuleFor(static d => d.PlusOneCount).NotNull();
        RuleFor(static d => d.LastUpdated)
            .NotNull()
            .NotEqual(Constants.InvalidDateTime);
    }
}