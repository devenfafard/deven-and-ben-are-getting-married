using beven.wedding.functions.Domain.Definitions;
using beven.wedding.functions.Infrastructure;

namespace beven.wedding.functions.Domain.Person;

public class PersonData
{
    public required string FirstName        { get; init; } = Constants.InvalidString;
    public required string LastName         { get; init; } = Constants.InvalidString;
    public required string GroupAlias       { get; init; } = Constants.InvalidString;
    public required DefconLevel DefconLevel { get; init; } = DefconLevel.Unknown;
    
    public string EmailAddress   { get; init; } = Constants.InvalidString;
    public string MailingAddress { get; init; } = Constants.InvalidString;
    public string PhoneNumber    { get; init; } = Constants.InvalidString;
}