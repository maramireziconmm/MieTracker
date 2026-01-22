using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService.Journey;

public class JourneyQueryService : BaseQueryService, IJourneyQueryService
{
    private readonly IMongoCollection<JourneyDto> _collection;

    public JourneyQueryService(IMongoDatabase mongoDatabase) : base(mongoDatabase)
    {
        _collection = MongoDatabase.GetCollection<JourneyDto>(JourneyDto.GetCollectionName());
    }

    public async Task<List<JourneyEntity>> GetAllAsync()
    {
        var query = await _collection.Find(x => true).ToListAsync();
        return query is null ? [] : query.Select(x => x.ToDomain()).ToList();
    }

    public async Task<JourneyEntity> GetByExternalSystemIdAsync(int externalId)
    {
        var filter = Builders<JourneyDto>.Filter.Eq(x => x.ExternalId, externalId);

        var dto = await _collection.Find(filter).FirstOrDefaultAsync();

        return dto.ToDomain();
    }

    public async Task<List<JourneyEntity>?> GetByLineNemonicAdnJourneyTypeAsync(string lineNemonic)
    {
        var filter = Builders<JourneyDto>.Filter.Eq(x => x.LineNemonic, lineNemonic);
        var query = await _collection.Find(filter).ToListAsync();
        return query?.Select(x => x.ToDomain()).ToList();
    }
}