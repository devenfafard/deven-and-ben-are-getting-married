using Azure.Communication.Email;
using beven.wedding.functions.Domain.PasscodeRequest;
using beven.wedding.functions.Domain.Person;
using beven.wedding.functions.Infrastructure.Email;
using beven.wedding.functions.Infrastructure.Email.Options;
using beven.wedding.functions.Infrastructure.TemplateRender;

namespace beven.wedding.functions.Functions.Passcode.Services;

public class PasscodeHandler(PersonRepository personRepository,
                             EmailOperationClient client,
                             EmailOptions options)
{
    public async Task HandleAsync(PasscodeData passcodeData)
    {
        var personData  = await personRepository.GetPersonByFullNameAsync(passcodeData.FirstName, passcodeData.LastName);
        var message = CreateNewEmailMessage(personData);
        
        await SendEmailAsync(message);
    }
    
    private EmailMessage CreateNewEmailMessage(PersonData personData)
    {
        var arguments = CreateTemplateArguments(personData);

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