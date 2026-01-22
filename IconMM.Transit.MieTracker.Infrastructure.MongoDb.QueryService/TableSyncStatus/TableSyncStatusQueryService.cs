using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService.TableSyncStatus;

public class TableSyncStatusQueryService : BaseQueryService, ITableSyncStatusQueryService
{
    private readonly IMongoCollection<TableSyncStatusDto> _collection;

    public TableSyncStatusQueryService(IMongoDatabase mongoDatabase) : base(mongoDatabase)
    {
        _collection = mongoDatabase.GetCollection<TableSyncStatusDto>(TableSyncStatusDto.GetCollectionName());
    }

    public async Task<List<TableSyncStatusEntity>> GetAllAsync()
    {
        var result = await _collection.Find(_ => true).ToListAsync();
        return result is null ? [] : result.Select(x => x.ToDomain()).ToList();
    }

    public async Task<TableSyncStatusEntity?> GetByNameAsync(string name)
    {
        var result = await _collection.Find(x => x.TableName == name).FirstOrDefaultAsync();
        return result?.ToDomain();
    }
}