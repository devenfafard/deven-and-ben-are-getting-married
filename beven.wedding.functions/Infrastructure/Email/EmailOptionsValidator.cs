using beven.wedding.functions.Infrastructure.Email.Options;
using FluentValidation;
using JetBrains.Annotations;

namespace beven.wedding.functions.Infrastructure.Email;

[UsedImplicitly]
public class EmailOptionsValidator : AbstractValidator<EmailOptions>
{
    public EmailOptionsValidator()
    {
        RuleFor(static o => o.ConnectionString).NotEmpty();
        
        RuleFor(static o => o.Sender)
            .NotEmpty()
            .EmailAddress();

        RuleFor(static e => !e.PasscodeRequestEmailContent.IsNullObject);
        RuleFor(static e => e.PasscodeRequestEmailContent.Subject).NotEmpty();
        RuleFor(static e => e.PasscodeRequestEmailContent.HtmlBodyTemplate).NotEmpty();
        RuleFor(static e => e.PasscodeRequestEmailContent.PlainTextBodyTemplate).NotEmpty();
        
        RuleFor(static e => !e.AnnouncementEmailContent.IsNullObject);
        RuleFor(static e => e.AnnouncementEmailContent.Subject).NotEmpty();
        RuleFor(static e => e.AnnouncementEmailContent.HtmlBodyTemplate).NotEmpty();
        RuleFor(static e => e.AnnouncementEmailContent.PlainTextBodyTemplate).NotEmpty();
        
        RuleFor(static e => !e.RsvpEmailContent.IsNullObject);
        RuleFor(static e => e.RsvpEmailContent.Subject).NotEmpty();
        RuleFor(static e => e.RsvpEmailContent.HtmlBodyTemplate).NotEmpty();
        RuleFor(static e => e.RsvpEmailContent.PlainTextBodyTemplate).NotEmpty();
    }
}