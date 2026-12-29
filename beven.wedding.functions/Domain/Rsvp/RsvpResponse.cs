using System.Text.Json.Serialization;
using beven.wedding.functions.Infrastructure.Common;

namespace beven.wedding.functions.Domain.Rsvp;

public record RsvpResponse : INullableObject
{
    public IEnumerable<RsvpDto> Responses { get; init; } = [];
    
    [JsonIgnore] public         bool         IsNullObject { get; private init; }
    [JsonIgnore] public static RsvpResponse NullObject   { get; } = new() { IsNullObject = true };
}