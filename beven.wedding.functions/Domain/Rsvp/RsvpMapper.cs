namespace beven.wedding.functions.Domain.Rsvp;

public class RsvpMapper
{
    public RsvpEntity MapToEntity(RsvpDto data)
    {
        return new RsvpEntity
        {
            FirstName      = data.FirstName,
            GroupAlias     = data.GroupAlias,
            WeddingEvent   = data.WeddingEvent,
            PlusOneCount   = data.PlusOneCount,
            AttendingEvent = data.AttendingEvent,
            LastUpdated    = DateTime.UtcNow
        };
    }
}