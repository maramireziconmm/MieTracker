using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository.Mie;

public class MieRepository : BaseQueryService, IMieRepository
{
    private readonly ILogger<MieRepository> _logger;
    private readonly IMongoCollection<MieDto> _mongoMieEntities;

    public MieRepository(IMongoDatabase mongoDatabase, ILogger<MieRepository> logger) : base(mongoDatabase)
    {
        _logger = logger;
        _mongoMieEntities = GetCollection<MieDto>(MieDto.GetCollectionName());
    }

    public async Task<MieEntity> CreateMieEntityAsync(MieEntity mieEntity)
    {
        //insert de la MIE en Mongo 
        _logger.LogDebug("Insertando MIE en Mongo: {MieEntity}", mieEntity.Denomination);

        try
        {
            var mongoMie = mieEntity.ToDto();
            await _mongoMieEntities.InsertOneAsync(mongoMie);

            return mieEntity;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating mie");
            return mieEntity;
        }
    }

    public async Task<List<MieEntity>> UpsertMultiple(List<MieEntity> mieEntities)
    {
        try
        {
            var validEntities = mieEntities
                .Select(x =>
                {
                    if (!ObjectId.TryParse(x.Id, out _)) x.Id = ObjectId.GenerateNewId().ToString();
                    return x;
                })
                .ToList();

            var models = validEntities
                .Select(entity =>
                    new ReplaceOneModel<MieDto>(
                        Builders<MieDto>.Filter.Eq(x => x.Id, ObjectId.Parse(entity.Id)),
                        entity.ToDto()
                    )
                    {
                        IsUpsert = true
                    }).ToList();

            if (models.Count == 0)
                return [];

            await _mongoMieEntities.BulkWriteAsync(models);

            var ids = validEntities.Select(d => ObjectId.Parse(d.Id)).ToList();
            var filter = Builders<MieDto>.Filter.In(x => x.Id, ids);

            var result = await _mongoMieEntities.Find(filter).ToListAsync();
            return result.Select(x => x.ToDomain()).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating multiple mies");
            return [];
        }
    }

    public async Task<bool> DeleteMultiple(List<MieEntity> mieEntities)
    {
        try
        {
            var validEntities = mieEntities
                .Where(e => ObjectId.TryParse(e.Id, out _))
                .ToList();

            var ids = validEntities.Select(mieEntity => ObjectId.Parse(mieEntity.Id)).ToList();
            var filter = Builders<MieDto>.Filter.In(x => x.Id, ids);
            await _mongoMieEntities.DeleteManyAsync(filter);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting multiple mies");
            return false;
        }
    }

    public async Task<List<MieEntity>> CreateMultiple(List<MieEntity> mieEntities)
    {
        try
        {
            var mongoEntities = mieEntities.Select(mieEntity => mieEntity.ToDto()).ToList();
            await _mongoMieEntities.InsertManyAsync(mongoEntities);
            return mongoEntities.Select(mieEntity => mieEntity.ToDomain()).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating multiple mies");
            return [];
        }
    }

    public Task<MieEntity> UpdateMieEntityAsync(MieEntity mieEntity)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteMieEntityAsync(MieEntity mieEntity)
    {
        throw new NotImplementedException();
    }
}