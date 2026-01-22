using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository.TrainRoute;

public class TrainRouteRepository : BaseQueryService, ITrainRouteRepository
{
    private readonly IMongoCollection<TrainRouteDto> _collection;
    private readonly ILogger<TrainRouteRepository> _logger;

    public TrainRouteRepository(IMongoDatabase mongoDatabase, ILogger<TrainRouteRepository> logger) : base(
        mongoDatabase)
    {
        _collection = MongoDatabase.GetCollection<TrainRouteDto>(TrainRouteDto.GetCollectionName());
        _logger = logger;
    }

    public async Task<List<TrainRouteEntity>> CreateMultiple(List<TrainRouteEntity> entities)
    {
        try
        {
            var dtos = entities.Select(x => x.ToDto()).ToList();
            await _collection.InsertManyAsync(dtos);
            return dtos.Select(x => x.ToDomain()).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating multiple train route");
            return [];
        }
    }

    public async Task<List<TrainRouteEntity>> UpsertMultiple(List<TrainRouteEntity> entities)
    {
        try
        {
            if (entities.Count == 0) return [];

            var models = new List<WriteModel<TrainRouteDto>>();

            foreach (var entity in entities)
            {
                var dto = entity.ToDto();

                // Si tiene Id válido, es un UPDATE
                if (!string.IsNullOrWhiteSpace(entity.Id) && ObjectId.TryParse(entity.Id, out var objectId))
                {
                    dto.Id = objectId;
                    models.Add(new ReplaceOneModel<TrainRouteDto>(
                        Builders<TrainRouteDto>.Filter.Eq(x => x.Id, objectId),
                        dto
                    ));
                }
                else
                {
                    // INSERT nuevo documento - generamos Id y lo asignamos
                    var newId = ObjectId.GenerateNewId();
                    dto.Id = newId;
                    entity.Id = newId.ToString(); // Actualizamos la entidad original
                    models.Add(new InsertOneModel<TrainRouteDto>(dto));
                }
            }

            var options = new BulkWriteOptions
            {
                IsOrdered = false
            };

            await _collection.BulkWriteAsync(models, options);

            var result = models.Select(model => model switch
                {
                    ReplaceOneModel<TrainRouteDto> replaceModel => replaceModel.Replacement,
                    InsertOneModel<TrainRouteDto> insertModel => insertModel.Document,
                    _ => null
                })
                .Where(dto => dto != null)
                .Select(dto => dto!.ToDomain())
                .ToList();

            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating multiple train route");
            return [];
        }
    }

    public async Task<bool> DeleteMultiple(List<TrainRouteEntity> entities)
    {
        try
        {
            var validEntities = entities
                .Where(e => ObjectId.TryParse(e.Id, out _))
                .ToList();

            var ids = validEntities.Select(x => ObjectId.Parse(x.Id)).ToList();
            var filter = Builders<TrainRouteDto>.Filter.In(x => x.Id, ids);
            await _collection.DeleteManyAsync(filter);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting multiple train route");
            return false;
        }
    }
}