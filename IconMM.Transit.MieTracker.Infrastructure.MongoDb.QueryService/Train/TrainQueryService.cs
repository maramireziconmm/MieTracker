using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService.Train;

public class TrainQueryService : BaseQueryService, ITrainQueryService
{
    private readonly IMongoCollection<TrainDto> _collection;

    public TrainQueryService(IMongoDatabase mongoDatabase) : base(mongoDatabase)
    {
        _collection = MongoDatabase.GetCollection<TrainDto>(TrainDto.GetCollectionName());
    }

    public async Task<List<TrainEntity>> GetAllAsync()
    {
        return (await _collection.Find(x => true).ToListAsync()).Select(x => x.ToDomain()).ToList();
    }

    public async Task<TrainEntity?> GetByTechnicalKeyDirAndExternalJourneyIdAsync(string technicalKey,
        Direction direction, int externalJourneyId)
    {
        var filter = Builders<TrainDto>.Filter.And(
            Builders<TrainDto>.Filter.Eq(x => x.TechnicalKey, technicalKey),
            Builders<TrainDto>.Filter.Eq(x => x.Direction, direction.ToString()),
            Builders<TrainDto>.Filter.Eq(x => x.ExternalJourneyId, externalJourneyId)
        );

        var result = await _collection.Find(filter).FirstOrDefaultAsync();
        return result?.ToDomain();
    }

    public async Task<TrainEntity?> GetByTechnicalKeyAsync(string technicalKey)
    {
        var filter = Builders<TrainDto>.Filter.Eq(x => x.TechnicalKey, technicalKey);
        var result = await _collection.Find(filter).FirstOrDefaultAsync();
        return result?.ToDomain();
    }

    public async Task<TrainEntity?> GetByTechnicalKeyAndDirAsync(string technicalKey, Direction direction)
    {
        var filter = Builders<TrainDto>.Filter.And(
            Builders<TrainDto>.Filter.Eq(x => x.TechnicalKey, technicalKey),
            Builders<TrainDto>.Filter.Eq(x => x.Direction, direction.ToString())
        );

        var result = await _collection.Find(filter).FirstOrDefaultAsync();
        return result?.ToDomain();
    }
}