using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService.CvRelation;

public class CvRelationQueryService : BaseQueryService, ICvRelationQueryService
{
    private readonly IMongoCollection<CvRelationDto> _collection;

    public CvRelationQueryService(IMongoDatabase mongoDatabase) : base(mongoDatabase)
    {
        _collection = mongoDatabase.GetCollection<CvRelationDto>(CvRelationDto.GetCollectionName());
    }

    public async Task<List<CvRelationEntity>> GetByLineDirAndFromCvAsync(string line, Direction dir, string cvFrom)
    {
        var entities = await _collection
            .Find(x => x.Line == line && x.Direction == dir.ToString() && x.From == cvFrom)
            .ToListAsync();

        return entities.Select(x => x.ToDomain()).ToList();
    }
}