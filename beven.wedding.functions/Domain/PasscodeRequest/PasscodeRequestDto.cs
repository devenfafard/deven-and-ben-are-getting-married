using System.Text.Json.Serialization;
using beven.wedding.functions.Infrastructure;
using beven.wedding.functions.Infrastructure.Common;

namespace beven.wedding.functions.Domain.PasscodeRequest;

public record PasscodeRequestDto : INullableObject
{
    public string FirstName { get; init; } = Constants.InvalidString;
    public string LastName  { get; init; } = Constants.InvalidString;

    [JsonIgnore] public static PasscodeRequestDto NullObject   { get; } = new() { IsNullObject = true };
    [JsonIgnore] public        bool               IsNullObject { get; private init; }
}