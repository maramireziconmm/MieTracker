using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository.CvStep;

public class CvStepRepository : BaseQueryService, ICvStepRepository
{
    private readonly IMongoCollection<CvStepDto> _collection;

    public CvStepRepository(IMongoDatabase mongoDatabase) : base(mongoDatabase)
    {
        _collection = mongoDatabase.GetCollection<CvStepDto>(CvStepDto.GetCollectionName());
    }

    public async Task<CvStepEntity> CreateAsync(CvStepEntity entity)
    {
        var dto = entity.ToDto();
        await _collection.InsertOneAsync(dto);
        return dto.ToDomain();
    }
}