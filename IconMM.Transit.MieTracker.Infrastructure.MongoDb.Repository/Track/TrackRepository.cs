using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository.Track;

public class TrackRepository : BaseQueryService, ITrackRepository
{
    private readonly IMongoCollection<TrackDto> _collection;
    private readonly ILogger<TrackRepository> _logger;

    public TrackRepository(IMongoDatabase mongoDatabase, ILogger<TrackRepository> logger) : base(mongoDatabase)
    {
        _logger = logger;
        _collection = MongoDatabase.GetCollection<TrackDto>(TrackDto.GetCollectionName());
    }

    public async Task<List<TrackEntity>> CreateMultiple(List<TrackEntity> entities)
    {
        try
        {
            var dtos = entities.Select(x => x.ToDto()).ToList();
            await _collection.InsertManyAsync(dtos);
            return dtos.Select(x => x.ToDomain()).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating multiple track");
            return [];
        }
    }

    public async Task<List<TrackEntity>> UpsertMultiple(List<TrackEntity> entities)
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
                    new ReplaceOneModel<TrackDto>(
                        Builders<TrackDto>.Filter.Eq(x => x.Id, ObjectId.Parse(entity.Id)),
                        entity.ToDto()
                    )
                    {
                        IsUpsert = true
                    }).ToList();

            if (models.Count == 0)
                return [];

            await _collection.BulkWriteAsync(models);

            var ids = validEntities.Select(d => ObjectId.Parse(d.Id)).ToList();
            var filter = Builders<TrackDto>.Filter.In(x => x.Id, ids);

            var result = await _collection.Find(filter).ToListAsync();
            return result.Select(x => x.ToDomain()).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating multiple track");
            return [];
        }
    }

    public async Task<bool> DeleteMultiple(List<TrackEntity> entities)
    {
        try
        {
            var validEntities = entities
                .Where(e => ObjectId.TryParse(e.Id, out _))
                .ToList();

            var ids = validEntities.Select(x => ObjectId.Parse(x.Id)).ToList();
            var filter = Builders<TrackDto>.Filter.In(x => x.Id, ids);
            await _collection.DeleteManyAsync(filter);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting multiple track");
            return false;
        }
    }
}