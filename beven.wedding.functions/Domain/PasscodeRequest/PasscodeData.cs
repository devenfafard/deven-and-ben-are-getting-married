using beven.wedding.functions.Infrastructure;

namespace beven.wedding.functions.Domain.PasscodeRequest;

public record PasscodeData
{
    public string FirstName { get; init; } = Constants.InvalidString;
    public string LastName  { get; init; } = Constants.InvalidString;
}