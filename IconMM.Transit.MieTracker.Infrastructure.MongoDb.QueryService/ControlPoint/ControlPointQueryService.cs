using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService.ControlPoint;

public class ControlPointQueryService : BaseQueryService, IControlPointQueryService
{
    private readonly IMongoCollection<ControlPointDto> _collection;

    public ControlPointQueryService(IMongoDatabase mongoDatabase) : base(mongoDatabase)
    {
        _collection = MongoDatabase.GetCollection<ControlPointDto>(ControlPointDto.GetCollectionName());
    }

    public async Task<List<ControlPointEntity>> GetAllAsync()
    {
        var query = await _collection.Find(x => true).ToListAsync();
        return query is null ? [] : query.Select(x => x.ToDomain()).ToList();
    }

    public async Task<ControlPointEntity?> GetByExternalIdAsync(int externalId)
    {
        var filter = Builders<ControlPointDto>.Filter.Eq(x => x.ExternalId, externalId);
        var query = await _collection.Find(filter).FirstOrDefaultAsync();
        return query?.ToDomain();
    }

    public async Task<ControlPointEntity?> GetByNemonicIdAsync(string nemonic)
    {
        var filter = Builders<ControlPointDto>.Filter.Eq(x => x.Nemonic, nemonic);
        var query = await _collection.Find(filter).FirstOrDefaultAsync();
        return query?.ToDomain();
    }

    public async Task<ControlPointEntity?> GetByMieNemonicAsync(string mieNemonic)
    {
        var filter = Builders<ControlPointDto>.Filter.Or(
            Builders<ControlPointDto>.Filter.Eq(x => x.MieNemonic, mieNemonic),
            Builders<ControlPointDto>.Filter.AnyEq(x => x.MieNemonicsExternalSystem, mieNemonic)
        );

        var query = await _collection.Find(filter).FirstOrDefaultAsync();
        return query?.ToDomain();
    }
}