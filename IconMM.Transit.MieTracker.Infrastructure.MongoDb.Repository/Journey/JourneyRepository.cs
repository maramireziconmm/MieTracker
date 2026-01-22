using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository.Journey;

public class JourneyRepository : BaseQueryService, IJourneyRepository
{
    private readonly IMongoCollection<JourneyDto> _collection;
    private readonly ILogger<JourneyRepository> _logger;

    public JourneyRepository(IMongoDatabase mongoDatabase, ILogger<JourneyRepository> logger) : base(mongoDatabase)
    {
        _logger = logger;
        _collection = MongoDatabase.GetCollection<JourneyDto>(JourneyDto.GetCollectionName());
    }

    public async Task<List<JourneyEntity>> UpsertMultiple(List<JourneyEntity> entities)
    {
        try
        {
            var validEntities = entities
                .Select(x =>
                {
                    if (!ObjectId.TryParse(x.Id, out _)) x.Id = ObjectId.GenerateNewId().ToString();
                    return x;
                })
                .ToList();

            var models = validEntities
                .Select(entity =>
                    new ReplaceOneModel<JourneyDto>(
                        Builders<JourneyDto>.Filter.Eq(x => x.Id, ObjectId.Parse(entity.Id)),
                        entity.ToDto()
                    )
                    {
                        IsUpsert = true
                    }).ToList();

            if (models.Count == 0)
                return [];

            await _collection.BulkWriteAsync(models);

            var ids = validEntities.Select(d => ObjectId.Parse(d.Id)).ToList();
            var filter = Builders<JourneyDto>.Filter.In(x => x.Id, ids);

            var result = await _collection.Find(filter).ToListAsync();
            return result.Select(x => x.ToDomain()).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating multiple journey");
            return [];
        }
    }

    public async Task<bool> DeleteMultiple(List<JourneyEntity> entities)
    {
        try
        {
            var validEntities = entities
                .Where(e => ObjectId.TryParse(e.Id, out _))
                .ToList();

            var ids = validEntities.Select(x => ObjectId.Parse(x.Id)).ToList();
            var filter = Builders<JourneyDto>.Filter.In(x => x.Id, ids);
            await _collection.DeleteManyAsync(filter);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting multiple journey");
            return false;
        }
    }

    public async Task<List<JourneyEntity>> CreateMultiple(List<JourneyEntity> entities)
    {
        try
        {
            var dtos = entities.Select(x => x.ToDto()).ToList();
            await _collection.InsertManyAsync(dtos);
            return dtos.Select(x => x.ToDomain()).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating multiple journey");
            return [];
        }
    }
}