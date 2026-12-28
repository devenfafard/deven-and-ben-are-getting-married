using beven.wedding.functions.Domain.Person;

namespace beven.wedding.functions.Domain;

public class PersonValidatorService(PersonRepository repository)
{
    public async Task<bool> IsPersonValidAsync(string groupAlias, string firstName)
    {
        return await repository.DoesPersonExistAsync(groupAlias, firstName);
    }
}