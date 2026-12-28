namespace beven.wedding.functions.Domain.Rsvp;

public class RsvpResponse
{
    public required IEnumerable<RsvpDto> Responses { get; init; } = [];
}