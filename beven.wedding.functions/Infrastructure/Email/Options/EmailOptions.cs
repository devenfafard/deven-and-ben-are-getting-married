using beven.wedding.functions.Infrastructure.Email.Data;

namespace beven.wedding.functions.Infrastructure.Email.Options;

public class EmailOptions
{
    public string           ConnectionString            { get; init; } = BevenConstants.InvalidString;
    public string           Sender                      { get; init; } = BevenConstants.InvalidString;
    public EmailContentData PasscodeRequestEmailContent { get; init; } = EmailContentData.NullObject;
    public EmailContentData RsvpEmailContent            { get; init; } = EmailContentData.NullObject;
    public EmailContentData AnnouncementEmailContent    { get; init; } = EmailContentData.NullObject;
}