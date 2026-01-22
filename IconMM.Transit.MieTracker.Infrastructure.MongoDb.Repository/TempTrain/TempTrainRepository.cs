using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository.TempTrain;

public class TempTrainRepository : BaseQueryService, ITempTrainRepository
{
    private readonly IMongoCollection<TempTrainDto> _collection;

    public TempTrainRepository(IMongoDatabase mongoDatabase) : base(mongoDatabase)
    {
        _collection = MongoDatabase.GetCollection<TempTrainDto>(TempTrainDto.GetCollectionName());
    }

    public async Task<TempTrainEntity?> AddAsync(TempTrainEntity entity)
    {
        await _collection
            .InsertOneAsync(entity.ToDto());
        return entity;
    }

    public async Task DeleteAsync(TempTrainEntity entity)
    {
        await _collection.DeleteOneAsync(x => x.Id.ToString() == entity.Id);
    }


    public Task UpdateAsync(TempTrainEntity tempTrainEntity)
    {
        throw new NotImplementedException();
    }
}