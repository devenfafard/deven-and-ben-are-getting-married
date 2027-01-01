using Azure.Communication.Email;
using beven.wedding.functions.Domain.Person;
using beven.wedding.functions.Infrastructure.Email;
using beven.wedding.functions.Infrastructure.Email.Options;
using beven.wedding.functions.Infrastructure.TemplateRender;
using Microsoft.Extensions.Logging;

namespace beven.wedding.functions.Functions.Onboarding.Services;

public class OnboardingHandler(ILogger<OnboardingHandler> logger,
                               PersonRepository repository, 
                               EmailOptions options,
                               EmailOperationClient client)
{
    public async Task OnboardNewUsers()
    {
        var peopleToOnboard = await repository.GetPeopleToOnboardAsync();

        logger.LogInformation($"Found '{peopleToOnboard.Count()}' people to onboard!");
        
        foreach (var person in peopleToOnboard)
        {
            var message = CreateNewEmailMessage(person);

            await SendEmailAsync(message);

            await repository.UpdatePersonAsync(person);
        }
    }

    private EmailMessage CreateNewEmailMessage(PersonData personData)
    {
        var arguments = CreateTemplateArguments(personData);

        var plainTextBody = TemplateRenderer.RenderTemplate(options.AnnouncementEmailContent.PlainTextBodyTemplate, arguments);
        var htmlBody = TemplateRenderer.RenderTemplate(options.AnnouncementEmailContent.HtmlBodyTemplate, arguments);

        var emailContent = new EmailContent(options.AnnouncementEmailContent.Subject)
        {
            Html      = htmlBody,
            PlainText = plainTextBody
        };

        var email = new EmailMessage(options.Sender, personData.EmailAddress, emailContent);

        return email;
    }

    private Dictionary<string, object?> CreateTemplateArguments(PersonData personData)
    {
        var arguments = new Dictionary<string, object?>();

        arguments.Add(nameof(personData.FirstName), personData.FirstName);
        arguments.Add(nameof(personData.GroupAlias), personData.GroupAlias);

        return arguments;
    }

    private async Task SendEmailAsync(EmailMessage message)
    {
        await client.SendAsync(message);
    }
}