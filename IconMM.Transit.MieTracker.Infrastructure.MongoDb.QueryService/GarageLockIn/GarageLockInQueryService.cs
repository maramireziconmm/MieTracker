using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService.GarageLockIn;

public class GarageLockInQueryService : BaseQueryService, IGarageLockInQueryService
{
    private readonly IMongoCollection<GarageLockInDto> _collection;

    public GarageLockInQueryService(IMongoDatabase mongoDatabase) : base(mongoDatabase)
    {
        _collection = MongoDatabase.GetCollection<GarageLockInDto>(GarageLockInDto.GetCollectionName());
    }

    public async Task<GarageLockInEntity?> GetGarageLockInByTecnicalKeyDirectionGarageLockInDenoAsync(
        string tecnicalKey, Direction direction)
    {
        var filter = Builders<GarageLockInDto>.Filter.Eq(x => x.TechnicalKey, tecnicalKey) &
                     Builders<GarageLockInDto>.Filter.Eq(x => x.Direction, (int)direction);

        var dto = await _collection.Find(filter).FirstOrDefaultAsync();
        if (dto is null) return null;
        return dto.ToEntity();
    }
}