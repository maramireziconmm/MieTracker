using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository.JourneyRoute;

public class JourneyRouteRepository : BaseQueryService, IJourneyRouteRepository
{
    private readonly IMongoCollection<JourneyRouteDto> _collection;
    private readonly ILogger<JourneyRouteRepository> _logger;

    public JourneyRouteRepository(IMongoDatabase mongoDatabase, ILogger<JourneyRouteRepository> logger) : base(
        mongoDatabase)
    {
        _logger = logger;
        _collection = MongoDatabase.GetCollection<JourneyRouteDto>(JourneyRouteDto.GetCollectionName());
    }

    public async Task<List<JourneyRouteEntity>> UpsertMultiple(List<JourneyRouteEntity> entities)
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
                    new ReplaceOneModel<JourneyRouteDto>(
                        Builders<JourneyRouteDto>.Filter.Eq(x => x.Id, ObjectId.Parse(entity.Id)),
                        entity.ToDto()
                    )
                    {
                        IsUpsert = true
                    }).ToList();

            if (models.Count == 0)
                return [];

            await _collection.BulkWriteAsync(models);

            var ids = validEntities.Select(d => ObjectId.Parse(d.Id)).ToList();
            var filter = Builders<JourneyRouteDto>.Filter.In(x => x.Id, ids);

            var result = await _collection.Find(filter).ToListAsync();
            return result.Select(x => x.ToDomain()).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating multiple journey route");
            return [];
        }
    }

    public async Task<bool> DeleteMultiple(List<JourneyRouteEntity> entities)
    {
        try
        {
            var validEntities = entities
                .Where(e => ObjectId.TryParse(e.Id, out _))
                .ToList();

            var ids = validEntities.Select(x => ObjectId.Parse(x.Id)).ToList();
            var filter = Builders<JourneyRouteDto>.Filter.In(x => x.Id, ids);
            await _collection.DeleteManyAsync(filter);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting multiple journey route");H
            return false;
        }
    }

    public async Task<List<JourneyRouteEntity>> CreateMultiple(List<JourneyRouteEntity> entities)
    {
        try
        {
            var dtos = entities.Select(x => x.ToDto()).ToList();
            await _collection.InsertManyAsync(dtos);
            return dtos.Select(x => x.ToDomain()).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating multiple journey route");
            return [];
        }
    }
}