namespace beven.wedding.functions.Domain.Rsvp;

public static class RsvpMapper
{
    public static RsvpEntity MapDataToEntity(RsvpData data)
    {
        return new RsvpEntity(data.GroupAlias, data.FirstName)
        {
            FirstName      = data.FirstName,
            GroupAlias     = data.GroupAlias,
            WeddingEvent   = data.WeddingEvent,
            PlusOneCount   = data.PlusOneCount,
            AttendingEvent = data.AttendingEvent,
            LastUpdated    = DateTime.UtcNow
        };
    }

    public static RsvpData MapDtoToData(RsvpDto dto)
    {
        return new RsvpData
        {
            FirstName      = dto.FirstName,
            GroupAlias     = dto.GroupAlias,
            WeddingEvent   = dto.WeddingEvent,
            PlusOneCount   = dto.PlusOneCount,
            AttendingEvent = dto.AttendingEvent,
            LastUpdated    = DateTime.UtcNow
        };
    }
}