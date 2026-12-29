using beven.wedding.functions.Infrastructure.Common;

namespace beven.wedding.functions.Infrastructure.Email.Data;

public class EmailContentData : INullableObject
{
    public string Subject               { get; init; } = Constants.InvalidString;
    public string PlainTextBodyTemplate { get; init; } = Constants.InvalidString;
    public string HtmlBodyTemplate      { get; init; } = Constants.InvalidString;

    public static EmailContentData NullObject   { get; } = new() { IsNullObject = true };
    public        bool             IsNullObject { get; private init; }
}