using Azure;
using Azure.Data.Tables;
using beven.wedding.functions.Infrastructure.Storage;
using beven.wedding.functions.Infrastructure.Storage.Definitions;

namespace beven.wedding.functions.Domain.Person;

public class PersonRepository(TableStorageClientProvider<PeopleDataTableName> client)
{
    private readonly TableClient _tableClient = client.GetTableOrThrow(PeopleDataTableName.InviteList);

    public async Task<IEnumerable<PersonData>> GetPeopleInGroupAsync(string groupAlias)
    {
        var results     = new List<PersonEntity>();
        var queryResult = _tableClient.QueryAsync<PersonEntity>(e => e.GroupAlias == groupAlias);

        await foreach (var page in queryResult.AsPages()) results.AddRange(page.Values);

        return results.Select(PersonMapper.MapEntityToData);
    }

    public async Task<IEnumerable<PersonData>> GetPeopleToOnboardAsync()
    {
        var results     = new List<PersonEntity>();
        var queryResult = _tableClient.QueryAsync<PersonEntity>(e => e.HasBeenOnboarded == false);

        await foreach (var page in queryResult.AsPages()) results.AddRange(page.Values);

        return results.Select(PersonMapper.MapEntityToData);
    }

    public async Task<PersonData> GetPersonByFullNameAsync(string firstName, string lastName)
    {
        var queryResult =
            await _tableClient.QueryAsync<PersonEntity>(e => e.FirstName == firstName &&
                                                             e.LastName == lastName)
                .SingleOrDefaultAsync();

        return PersonMapper.MapEntityToData(queryResult);
    }

    public async Task<PersonData> GetPersonAsync(string groupAlias, string firstName)
    {
        var queryResult =
            await _tableClient.GetEntityIfExistsAsync<PersonEntity>(groupAlias, firstName);

        return queryResult.HasValue && queryResult.Value is not null
            ? PersonMapper.MapEntityToData(queryResult.Value)
            : PersonData.NullObject;
    }

    public async Task<bool> DoesPersonExistAsync(string groupAlias, string firstName)
    {
        var entity = await _tableClient.GetEntityIfExistsAsync<PersonEntity>(groupAlias, firstName);

        return entity.HasValue;
    }

    public async Task UpdatePersonAsync(PersonData data)
    {
        var updatedPerson = PersonMapper.UpdateForOnboarding(data);
        var entity        = PersonMapper.MapDataToEntity(updatedPerson);

        await _tableClient.UpdateEntityAsync(entity, ETag.All);
    }
}