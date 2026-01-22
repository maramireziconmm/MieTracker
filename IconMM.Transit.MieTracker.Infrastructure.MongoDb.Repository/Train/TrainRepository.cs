using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository.Train;

public class TrainRepository : BaseQueryService, ITrainRepository
{
    private readonly IMongoCollection<TrainDto> _collection;
    private readonly ILogger<TrainRepository> _logger;

    public TrainRepository(IMongoDatabase mongoDatabase, ILogger<TrainRepository> logger) : base(mongoDatabase)
    {
        _collection = MongoDatabase.GetCollection<TrainDto>(TrainDto.GetCollectionName());
        _logger = logger;
    }

    public async Task<List<TrainEntity>> CreateMultiple(List<TrainEntity> entities)
    {
        try
        {
            var dtos = entities.Select(x => x.ToDto()).ToList();
            await _collection.InsertManyAsync(dtos);
            return dtos.Select(x => x.ToDomain()).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating multiple train");
            return [];
        }
    }

    public async Task<List<TrainEntity>> UpsertMultiple(List<TrainEntity> entities)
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
                    new ReplaceOneModel<TrainDto>(
                        Builders<TrainDto>.Filter.Eq(x => x.Id, ObjectId.Parse(entity.Id)),
                        entity.ToDto()
                    )
                    {
                        IsUpsert = true
                    }).ToList();

            if (models.Count == 0)
                return [];

            await _collection.BulkWriteAsync(models);

            var ids = validEntities.Select(d => ObjectId.Parse(d.Id)).ToList();
            var filter = Builders<TrainDto>.Filter.In(x => x.Id, ids);

            var result = await _collection.Find(filter).ToListAsync();
            return result.Select(x => x.ToDomain()).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating multiple train");
            return [];
        }
    }

    public async Task<TrainEntity?> UpdateOneAsync(TrainEntity entity)
    {
        try
        {
            var model = entity.ToDto();

            var filter = Builders<TrainDto>.Filter.Eq(x => x.Id, ObjectId.Parse(entity.Id));
            var update = Builders<TrainDto>.Update
                .Set(x => x.ExternalId, model.ExternalId)
                .Set(x => x.ExternalJourneyId, model.ExternalJourneyId)
                .Set(x => x.Direction, model.Direction)
                .Set(x => x.TechnicalKey, model.TechnicalKey)
                .Set(x => x.MieKey, model.MieKey)
                .Set(x => x.StartAt, model.StartAt)
                .Set(x => x.TechnicalStartAt, model.TechnicalStartAt)
                .Set(x => x.EndAt, model.EndAt)
                .Set(x => x.ExternalCurrentTrackId, model.ExternalCurrentTrackId)
                .Set(x => x.IsScheduleForStabling, model.IsScheduleForStabling);

            await _collection.UpdateOneAsync(filter, update);
            return model.ToDomain();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating one train");
            return null;
        }
    }

    public async Task<bool> DeleteMultiple(List<TrainEntity> entities)
    {
        try
        {
            var validEntities = entities
                .Where(e => ObjectId.TryParse(e.Id, out _))
                .ToList();

            var ids = validEntities.Select(x => ObjectId.Parse(x.Id)).ToList();
            var filter = Builders<TrainDto>.Filter.In(x => x.Id, ids);
            await _collection.DeleteManyAsync(filter);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting multiple train");
            return false;
        }
    }
}