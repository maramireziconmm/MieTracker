using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository.ErrorFrame;

public class ErrorFrameRepository : BaseQueryService, IErrorFrameRepository
{
    private readonly IMongoCollection<ErrorFrameDto> _mongoCollection;

    public ErrorFrameRepository(IMongoDatabase mongoDatabase) : base(mongoDatabase)
    {
        _mongoCollection = GetCollection<ErrorFrameDto>(ErrorFrameDto.GetCollectionName());
    }

    public async Task<ErrorFrameEntity> AddAsync(ErrorFrameEntity errorFrame)
    {
        await _mongoCollection.InsertOneAsync(errorFrame.ToDto());
        return errorFrame;
    }
}