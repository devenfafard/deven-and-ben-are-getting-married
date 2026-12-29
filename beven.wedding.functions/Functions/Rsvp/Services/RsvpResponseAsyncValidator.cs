using beven.wedding.functions.Domain;
using beven.wedding.functions.Domain.Rsvp;
using FluentValidation;

namespace beven.wedding.functions.Functions.Rsvp.Services;

public class RsvpResponseAsyncValidator : AbstractValidator<RsvpResponse>
{
    public RsvpResponseAsyncValidator(PersonValidatorService service)
    {
        RuleFor(static r => r.Responses).NotNull();
        RuleForEach(static r => r.Responses).ChildRules(response =>
        {
            response.RuleFor(static d => d.FirstName).NotEmpty();
            response.RuleFor(static d => d.GroupAlias).NotEmpty();

            response.RuleFor(static d => d)
                .MustAsync(async (x, _) => await service.IsPersonValidAsync(x.GroupAlias, x.FirstName))
                .WithMessage("Person does not exist");

            response.RuleFor(static d => d.WeddingEvent)
                .NotEmpty()
                .IsInEnum();

            response.RuleFor(static d => d.PlusOneCount).NotNull();
        });
    }
}