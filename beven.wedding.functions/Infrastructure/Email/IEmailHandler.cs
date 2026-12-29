using Azure.Communication.Email;

namespace beven.wedding.functions.Infrastructure.Email;

public interface IEmailHandler
{
    Task<bool> SendEmailAsync(EmailMessage message);
}