using beven.wedding.functions.Infrastructure.Common;

namespace beven.wedding.functions.Infrastructure.Email.Data;

public class EmailContentData : INullableObject
{
    public string Subject               { get; init; } = BevenConstants.InvalidString;
    public string PlainTextBodyTemplate { get; init; } = BevenConstants.InvalidString;
    public string HtmlBodyTemplate      { get; init; } = BevenConstants.InvalidString;

    public static EmailContentData NullObject => new() { IsNullObject = true };
    public        bool             IsNullObject { get; private init; }
}