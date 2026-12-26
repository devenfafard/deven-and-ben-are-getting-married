namespace beven.wedding.functions.Domain.Rsvp;

public class RsvpMapper
{
    public RsvpEntity MapToEntity(RsvpData data)
    {
        return new RsvpEntity
        {
            FirstName              = data.FirstName,
            GroupAlias             = data.GroupAlias,
            WeddingEventSerialized = data.WeddingEvent.ToString(),
            PlusOneCount           = data.PlusOneCount,
            AttendingEvent         = data.AttendingEvent,
            LastUpdated            = data.LastUpdated
        };
    }
}