using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService.JourneyRoute;

public class JourneyRouteQueryService : BaseQueryService, IJourneyRouteQueryService
{
    private readonly IMongoCollection<JourneyRouteDto> _collection;

    public JourneyRouteQueryService(IMongoDatabase mongoDatabase) : base(mongoDatabase)
    {
        _collection = MongoDatabase.GetCollection<JourneyRouteDto>(JourneyRouteDto.GetCollectionName());
    }

    public async Task<List<JourneyRouteEntity>> GetAllAsync()
    {
        var query = await _collection.Find(x => true).ToListAsync();
        return query is null ? [] : query.Select(x => x.ToDomain()).ToList();
    }

    public async Task<List<JourneyRouteEntity>> GetRouteByExternalJourneyIdDir(int externalJourneyId,
        Direction direction)
    {
        var query = await _collection
            .Find(x => x.ExternalJourneyId == externalJourneyId && x.Direction == direction.ToString())
            .ToListAsync();

        return query.Select(x => x.ToDomain()).OrderBy(x => x.Order).ToList();
    }
}