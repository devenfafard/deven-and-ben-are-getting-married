using System.ComponentModel.DataAnnotations;
using System.Reflection;
using Azure.Communication.Email;
using beven.wedding.functions.Domain.Person;
using beven.wedding.functions.Domain.Rsvp;
using beven.wedding.functions.Infrastructure.Email;
using beven.wedding.functions.Infrastructure.Email.Options;
using beven.wedding.functions.Infrastructure.TemplateRender;

namespace beven.wedding.functions.Functions.Rsvp.Services;

public class RsvpHandler(RsvpRepository rsvpRepository,
                         PersonRepository personRepository,
                         EmailOperationClient client,
                         EmailOptions options)
{
    public async Task HandleAsync(IEnumerable<RsvpData> responseData)
    {
        foreach(var response in responseData)
        {
            await rsvpRepository.UpdateRsvpAsync(response);
            await SendRsvpEmailConfirmationMessageAsync(response);
        }
    }

    private async Task SendRsvpEmailConfirmationMessageAsync(RsvpData rsvpData)
    {
        var personData = await personRepository.GetPersonAsync(rsvpData.GroupAlias, rsvpData.FirstName);
        var message    = CreateNewEmailMessage(rsvpData, personData);
        
        await SendEmailAsync(message);
    }

    private EmailMessage CreateNewEmailMessage(RsvpData rsvpData, PersonData personData)
    {
        var arguments = CreateTemplateArguments(rsvpData);

        var plainTextBody = TemplateRenderer.RenderTemplate(options.RsvpEmailContent.PlainTextBodyTemplate, arguments);
        var htmlBody      = TemplateRenderer.RenderTemplate(options.RsvpEmailContent.HtmlBodyTemplate, arguments);

        var emailContent = new EmailContent(options.PasscodeRequestEmailContent.Subject)
        {
            Html      = htmlBody,
            PlainText = plainTextBody
        };

        var email = new EmailMessage(options.Sender, personData.EmailAddress, emailContent);

        return email;
    }

    private Dictionary<string, object?> CreateTemplateArguments(RsvpData rsvpData)
    {
        var arguments = new Dictionary<string, object?>();

        arguments.Add(nameof(rsvpData.FirstName), rsvpData.FirstName);
        arguments.Add(nameof(rsvpData.WeddingEvent),
            rsvpData.WeddingEvent.GetType()
                .GetMember(rsvpData.WeddingEvent.ToString()).First().GetCustomAttribute<DisplayAttribute>().Name ?? rsvpData.WeddingEvent.ToString());
        arguments.Add(nameof(rsvpData.AttendingEvent), rsvpData.AttendingEvent ? "Yes" : "No");
        arguments.Add(nameof(rsvpData.PlusOneCount), rsvpData.PlusOneCount);
        arguments.Add(nameof(rsvpData.LastUpdated), rsvpData.LastUpdated.ToLocalTime());

        return arguments;
    }

    private async Task SendEmailAsync(EmailMessage message)
    {
        await client.SendAsync(message);
    }
}