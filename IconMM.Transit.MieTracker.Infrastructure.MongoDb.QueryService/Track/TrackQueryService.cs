using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService.Track;

public class TrackQueryService : BaseQueryService, ITrackQueryService
{
    private readonly IMongoCollection<TrackDto> _collection;

    public TrackQueryService(IMongoDatabase mongoDatabase) : base(mongoDatabase)
    {
        _collection = MongoDatabase.GetCollection<TrackDto>(TrackDto.GetCollectionName());
    }

    public async Task<List<TrackEntity>> GetAllAsync()
    {
        var query = await _collection.Find(x => true).ToListAsync();
        return query is null ? [] : query.Select(x => x.ToDomain()).ToList();
    }

    public async Task<TrackEntity?> GetByDenominationAsync(string denomination)
    {
        var dto = await _collection
            .Find(x => x.Denomination == denomination)
            .FirstOrDefaultAsync();

        return dto?.ToDomain();
    }

    public async Task<TrackEntity?> GetByDenominationAndDirectionAsync(string denomination, Direction direction)
    {
        var filter = Builders<TrackDto>.Filter.And(
            Builders<TrackDto>.Filter.Eq(x => x.Denomination, denomination),
            Builders<TrackDto>.Filter.Eq(x => x.Direction, direction.ToString())
        );

        var dto = await _collection.Find(filter).FirstOrDefaultAsync();
        return dto?.ToDomain();
    }
}