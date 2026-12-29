using beven.wedding.functions.Domain.Definitions;
using beven.wedding.functions.Infrastructure;

namespace beven.wedding.functions.Domain.Rsvp;

public record RsvpData
{
    public required string       FirstName      { get; init; } = Constants.InvalidString;
    public required string       GroupAlias     { get; init; } = Constants.InvalidString;
    public required WeddingEvent WeddingEvent   { get; init; } = WeddingEvent.Unknown;
    public required int          PlusOneCount   { get; init; } = Constants.InvalidInteger;
    public required bool         AttendingEvent { get; init; } = false;
    public required DateTime     LastUpdated    { get; init; } = Constants.InvalidDateTime;
}