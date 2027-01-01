using beven.wedding.functions.Infrastructure;

namespace beven.wedding.functions.Domain.PasscodeRequest;

public record PasscodeData
{
    public string FirstName { get; init; } = BevenConstants.InvalidString;
    public string LastName  { get; init; } = BevenConstants.InvalidString;
}