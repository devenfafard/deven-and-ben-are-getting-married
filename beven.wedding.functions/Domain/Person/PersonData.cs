using System.Text.Json.Serialization;
using beven.wedding.functions.Domain.Definitions;
using beven.wedding.functions.Infrastructure;
using beven.wedding.functions.Infrastructure.Common;

namespace beven.wedding.functions.Domain.Person;

public record PersonData : INullableObject
{
    public string      FirstName    { get; init; } = Constants.InvalidString;
    public string      LastName     { get; init; } = Constants.InvalidString;
    public string      GroupAlias   { get; init; } = Constants.InvalidString;
    public DefconLevel DefconLevel  { get; init; } = DefconLevel.Unknown;
    public string      EmailAddress { get; init; } = Constants.InvalidString;

    public string MailingAddress { get; init; } = Constants.InvalidString;
    public string PhoneNumber    { get; init; } = Constants.InvalidString;
    
    [JsonIgnore] public static PersonData NullObject   { get; } = new() { IsNullObject = true };
    [JsonIgnore] public        bool       IsNullObject { get; private init; }
}