namespace beven.wedding.functions.Domain.Person;

public static class PersonMapper
{
    public static PersonData MapEntityToData(PersonEntity entity)
    {
        return new PersonData
        {
            FirstName    = entity.FirstName,
            LastName     = entity.LastName,
            GroupAlias   = entity.GroupAlias,
            DefconLevel  = entity.DefconLevel,
            EmailAddress = entity.EmailAddress
        };
    }
}