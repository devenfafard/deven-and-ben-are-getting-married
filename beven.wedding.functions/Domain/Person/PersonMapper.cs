namespace beven.wedding.functions.Domain.Person;

public static class PersonMapper
{
    public static PersonData MapEntityToData(PersonEntity entity)
    {
        return new PersonData
        {
            FirstName        = entity.FirstName,
            LastName         = entity.LastName,
            GroupAlias       = entity.GroupAlias,
            DefconLevel      = entity.DefconLevel,
            EmailAddress     = entity.EmailAddress,
            HasBeenOnboarded = entity.HasBeenOnboarded
        };
    }

    public static PersonEntity MapDataToEntity(PersonData data)
    {
        return new PersonEntity(data.GroupAlias, data.FirstName)
        {
            FirstName        = data.FirstName,
            LastName         = data.LastName,
            GroupAlias       = data.GroupAlias,
            DefconLevel      = data.DefconLevel,
            EmailAddress     = data.EmailAddress,
            HasBeenOnboarded = data.HasBeenOnboarded
        };
    }
    
    public static PersonData UpdateForOnboarding(PersonData data) => data with
    {
        HasBeenOnboarded = true
    };
}