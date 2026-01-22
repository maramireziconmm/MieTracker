using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using MongoDB.Bson;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;

public static class TableSyncStatusMapper
{
    public static TableSyncStatusEntity ToDomain(this TableSyncStatusDto syncStatusDto)
    {
        return new TableSyncStatusEntity
        {
            Id = syncStatusDto.Id.ToString(),
            TableName = syncStatusDto.TableName,
            LastUpdate = syncStatusDto.LastUpdate.ToLocalTime()
        };
    }

    public static TableSyncStatusDto ToDto(this TableSyncStatusEntity entity)
    {
        ObjectId parsedId;

        if (!ObjectId.TryParse(entity.Id, out parsedId)) parsedId = ObjectId.GenerateNewId();

        return new TableSyncStatusDto
        {
            Id = parsedId,
            TableName = entity.TableName,
            LastUpdate = entity.LastUpdate
        };
    }
}