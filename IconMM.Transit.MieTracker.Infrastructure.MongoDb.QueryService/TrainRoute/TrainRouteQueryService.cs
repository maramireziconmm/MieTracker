using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;
using MongoDB.Bson;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService.TrainRoute;

public class TrainRouteQueryService : BaseQueryService, ITrainRouteQueryService
{
    private readonly IMongoCollection<TrainRouteDto> _collection;

    public TrainRouteQueryService(IMongoDatabase mongoDatabase) : base(mongoDatabase)
    {
        _collection = MongoDatabase.GetCollection<TrainRouteDto>(TrainRouteDto.GetCollectionName());
    }

    public async Task<List<TrainRouteEntity>> GetAllAsync()
    {
        return (await _collection.Find(x => true).ToListAsync()).Select(x => x.ToDomain()).ToList();
    }

    public async IAsyncEnumerable<TrainRouteEntity> GetAllStreamAsync(int batchSize = 10_000)
    {
        var options = new FindOptions
        {
            BatchSize = batchSize,
            NoCursorTimeout = true // Para evitar timeouts en consultas largas
        };

        var cursor = await _collection
            .Find(x => true, options)
            .ToCursorAsync();

        while (await cursor.MoveNextAsync())
            foreach (var dto in cursor.Current)
                yield return dto.ToDomain();
    }

    public async Task<List<TrainRouteEntity>?> GetByExternalTrainId(int externalTrainId)
    {
        var filter = Builders<TrainRouteDto>.Filter.Eq(x => x.ExternalTrainId, externalTrainId);
        var result = await _collection.Find(filter).ToListAsync();
        return result?.Select(x => x.ToDomain()).OrderBy(x => x.Order).ToList();
    }

    public async Task<List<TrainRouteEntity>?> GetByTechnicalKeyAsync(string technicalKey)
    {
        var filter = Builders<TrainRouteDto>.Filter.Eq(x => x.TechnicalKey, technicalKey);
        var result = await _collection.Find(filter).ToListAsync();
        return result?.Select(x => x.ToDomain()).OrderBy(x => x.Order).ToList();
    }

    public async Task<TrainRouteEntity?> GetByExternalTrainIdTechnicalKeyExtControlPointIdAsync(int externalTrainId,
        string technicalKey, int externalControlPointId)
    {
        var filter = Builders<TrainRouteDto>.Filter.And(
            Builders<TrainRouteDto>.Filter.Eq(x => x.ExternalTrainId, externalTrainId),
            Builders<TrainRouteDto>.Filter.Eq(x => x.TechnicalKey, technicalKey),
            Builders<TrainRouteDto>.Filter.Eq(x => x.ExternalControlPointId, externalControlPointId)
        );

        var result = await _collection.Find(filter).FirstOrDefaultAsync();
        return result?.ToDomain();
    }

    public async Task<TrainRouteEntity?> GetByControlPointNemonicAndTrainIdAsync(string controlPointNemonic, int trainId)
    {
        var lookupStage = new BsonDocument("$lookup", new BsonDocument
        {
            { "from", "Control_Points" },
            { "localField", "external_control_point_id" },
            { "foreignField", "external_id" },
            { "as", "control_point" }
        });

        var result = await _collection
            .Aggregate()
            .Match(x => x.ExternalTrainId == trainId)
            .AppendStage<BsonDocument>(lookupStage)
            .AppendStage<BsonDocument>(new BsonDocument("$unwind", "$control_point"))
            .AppendStage<BsonDocument>(new BsonDocument("$match", new BsonDocument
            {
                {"$or", new BsonArray
                {
                    new BsonDocument("control_point.mie_nemonic", controlPointNemonic),
                    new BsonDocument("control_point.mie_nemonics_external_system", controlPointNemonic)  
                }}
            }))
            .AppendStage<BsonDocument>(new BsonDocument("$project", new BsonDocument
            {
                { "control_point", 0 }
            }))
            .As<TrainRouteDto>()
            .ToListAsync();

        return result.FirstOrDefault()?.ToDomain();
    }
    
    public async Task<List<TrainRouteEntity>> GetByControlPointNemonicAndTrainIdListAsync(string controlPointNemonic, int trainId)
    {
        var lookupStage = new BsonDocument("$lookup", new BsonDocument
        {
            { "from", "Control_Points" },
            { "localField", "external_control_point_id" },
            { "foreignField", "external_id" },
            { "as", "control_point" }
        });

        var result = await _collection
            .Aggregate()
            .Match(x => x.ExternalTrainId == trainId)
            .AppendStage<BsonDocument>(lookupStage)
            .AppendStage<BsonDocument>(new BsonDocument("$unwind", "$control_point"))
            .AppendStage<BsonDocument>(new BsonDocument("$match", new BsonDocument
            {
                {"$or", new BsonArray
                {
                    new BsonDocument("control_point.mie_nemonic", controlPointNemonic),
                    new BsonDocument("control_point.mie_nemonics_external_system", controlPointNemonic)  
                }}
            }))
            .AppendStage<BsonDocument>(new BsonDocument("$project", new BsonDocument
            {
                { "control_point", 0 }
            }))
            .As<TrainRouteDto>()
            .ToListAsync();

        return result.Select(x => x.ToDomain()).ToList();
    }
}