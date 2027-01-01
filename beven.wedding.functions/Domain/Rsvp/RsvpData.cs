using beven.wedding.functions.Domain.Definitions;
using beven.wedding.functions.Infrastructure;

namespace beven.wedding.functions.Domain.Rsvp;

public record RsvpData
{
    public required string       FirstName      { get; init; } = BevenConstants.InvalidString;
    public required string       GroupAlias     { get; init; } = BevenConstants.InvalidString;
    public required WeddingEvent WeddingEvent   { get; init; } = WeddingEvent.Unknown;
    public required int          PlusOneCount   { get; init; } = BevenConstants.InvalidInteger;
    public required bool         AttendingEvent { get; init; }
    public required DateTime     LastUpdated    { get; init; } = BevenConstants.InvalidDateTime;
}