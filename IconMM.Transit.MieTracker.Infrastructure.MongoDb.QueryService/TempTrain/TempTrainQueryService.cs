using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService.TempTrain;

public class TempTrainQueryService : BaseQueryService, ITempTrainQueryService
{
    private readonly IMongoCollection<TempTrainDto> _collection;


    public TempTrainQueryService(IMongoDatabase mongoDatabase) : base(mongoDatabase)
    {
        _collection = MongoDatabase.GetCollection<TempTrainDto>(TempTrainDto.GetCollectionName());
    }


    public async Task<TempTrainEntity?> GetByTrainLineAndDirectionAsync(string technicalKey, Direction direction,
        int journeyExternalId)
    {
        var filter = Builders<TempTrainDto>.Filter.And(
            Builders<TempTrainDto>.Filter.Eq(x => x.TechnicalKey, technicalKey),
            Builders<TempTrainDto>.Filter.Eq(x => x.OriginalDirection, (int)direction),
            Builders<TempTrainDto>.Filter.Eq(x => x.ExternalJourneyId, journeyExternalId)
        );

        var tmptrain = await _collection.Find(filter).FirstOrDefaultAsync();
        if (tmptrain is null) return null;
        return tmptrain.ToEntity();
    }

    public async Task<TempTrainEntity?> GetByTechnicalKeyAndControlPointMieNemonicAsync(string technicalKey,
        string controlPointMieNemonic)
    {
        var filter = Builders<TempTrainDto>.Filter.And(
            Builders<TempTrainDto>.Filter.Eq(x => x.TechnicalKey, technicalKey),
            Builders<TempTrainDto>.Filter.Eq(x => x.ControlPointMieNemonic, controlPointMieNemonic)
        );

        var tmptrain = await _collection.Find(filter).FirstOrDefaultAsync();
        if (tmptrain is null) return null;
        return tmptrain.ToEntity();
    }
}