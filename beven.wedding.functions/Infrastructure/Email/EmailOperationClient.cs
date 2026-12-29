using Azure;
using Azure.Communication.Email;
using beven.wedding.functions.Infrastructure.Email.Options;

namespace beven.wedding.functions.Infrastructure.Email;

public class EmailOperationClient(EmailOptions options)
{
    public async Task SendAsync(EmailMessage message)
    {
        var client = GetClient();

        await client.SendAsync(WaitUntil.Completed, message);
    }

    private EmailClient GetClient() => new(options.ConnectionString);
}