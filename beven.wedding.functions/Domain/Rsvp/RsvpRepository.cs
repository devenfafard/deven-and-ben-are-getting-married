using Azure.Data.Tables;
using beven.wedding.functions.Infrastructure.Storage;
using beven.wedding.functions.Infrastructure.Storage.Definitions;

namespace beven.wedding.functions.Domain.Rsvp;

public class RsvpRepository(TableStorageClientProvider<PeopleDataTableName> client)
{
    private readonly TableClient _tableClient = client.GetTableOrThrow(PeopleDataTableName.EngagementPartyResponses);

    public async Task UpdateRsvpAsync(RsvpData rsvpData)
    {
        var entity = RsvpMapper.MapDataToEntity(rsvpData);

        await _tableClient.UpsertEntityAsync(entity);
    }
}