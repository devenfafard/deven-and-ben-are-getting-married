using System.Text.Json.Serialization;
using beven.wedding.functions.Infrastructure.Common;

namespace beven.wedding.functions.Infrastructure.Email.Data;

public class EmailContentData : INullableObject
{
    public string Subject { get; init; } = Constants.InvalidString;
    public string PlainTextBody { get; init; } = Constants.InvalidString;
    public string HtmlBody { get; init; } = Constants.InvalidString;
    public string PasscodePlaceholder { get; init; } = Constants.InvalidString;
    public string FirstNamePlaceholder { get; init; } = Constants.InvalidString;

    [JsonIgnore] public static EmailContentData NullObject { get; } = new() { IsNullObject = false };

    public bool IsNullObject { get; private init; }
}