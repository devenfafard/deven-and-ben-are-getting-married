using beven.wedding.functions.Infrastructure.Email.Data;

namespace beven.wedding.functions.Infrastructure.Email.Options;

public class EmailOptions
{
    public string           ConnectionString            { get; init; } = Constants.InvalidString;
    public string           Sender                      { get; init; } = Constants.InvalidString;
    public EmailContentData PasscodeRequestEmailContent { get; init; } = EmailContentData.NullObject;
    public EmailContentData RsvpEmailContent            { get; init; } = EmailContentData.NullObject;
}