using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;
using MongoDB.Bson;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository.TableSyncStatus;

public class TableSyncStatusRepository : BaseQueryService, ITableSyncStatusRepository
{
    private readonly IMongoCollection<TableSyncStatusDto> _collection;

    public TableSyncStatusRepository(IMongoDatabase mongoDatabase) : base(mongoDatabase)
    {
        _collection = GetCollection<TableSyncStatusDto>(TableSyncStatusDto.GetCollectionName());
    }

    public async Task<List<TableSyncStatusEntity>> UpsertAsync(List<TableSyncStatusEntity> entities)
    {
        var validEntities = entities.Select(x =>
        {
            if (!ObjectId.TryParse(x.Id, out _)) x.Id = ObjectId.GenerateNewId().ToString();
            return x;
        }).ToList();

        var models = validEntities.Select(entity =>
            new ReplaceOneModel<TableSyncStatusDto>(
                Builders<TableSyncStatusDto>.Filter.Eq(x => x.Id, ObjectId.Parse(entity.Id)),
                entity.ToDto()
            )
            {
                IsUpsert = true
            }).ToList();

        await _collection.BulkWriteAsync(models);

        var ids = validEntities.Select(d => ObjectId.Parse(d.Id)).ToList();

        var filter = Builders<TableSyncStatusDto>.Filter.In(x => x.Id, ids);
        return (await _collection.Find(filter).ToListAsync()).Select(x => x.ToDomain()).ToList();
    }
}