using System.Text.Json.Serialization;
using beven.wedding.functions.Domain.Definitions;
using beven.wedding.functions.Infrastructure;
using beven.wedding.functions.Infrastructure.Storage;

namespace beven.wedding.functions.Domain.Rsvp;

public record RsvpEntity : EntityBase
{
    [JsonConstructor]
    public RsvpEntity()
    {
        // Required for deserialization.
    }

    /// <param name="groupAlias">
    ///     String representation of someone's group alias. Each alias may have one or more people
    ///     assigned to it.
    /// </param>
    /// <param name="firstName">String representation of someone's first name.</param>
    public RsvpEntity(string groupAlias, string firstName)
    {
        PartitionKey = groupAlias;
        RowKey       = firstName;
    }

    public required string       FirstName      { get; init; } = BevenConstants.InvalidString;
    public required string       GroupAlias     { get; init; } = BevenConstants.InvalidString;
    public required WeddingEvent WeddingEvent   { get; init; } = WeddingEvent.Unknown;
    public required int          PlusOneCount   { get; init; } = BevenConstants.InvalidInteger;
    public required bool         AttendingEvent { get; init; }
    public required DateTime     LastUpdated    { get; init; } = BevenConstants.InvalidDateTime;
}