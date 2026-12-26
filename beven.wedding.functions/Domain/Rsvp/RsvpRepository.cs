using Azure.Data.Tables;
using beven.wedding.functions.Infrastructure.Storage;
using beven.wedding.functions.Infrastructure.Storage.Definitions;

namespace beven.wedding.functions.Domain.Rsvp;

public class RsvpRepository(TableStorageClientProvider<PeopleDataTableName> client, RsvpMapper mapper)
{
    private readonly TableClient _tableClient = client.GetTableOrThrow(PeopleDataTableName.EngagementPartyResponses);

    public async Task UpdateRsvp(IEnumerable<RsvpData> responses)
    {
        var entities = responses.Select(mapper.MapToEntity);

        foreach (var entity in entities)
        {
            await _tableClient.UpsertEntityAsync(entity);
        }
    }
}