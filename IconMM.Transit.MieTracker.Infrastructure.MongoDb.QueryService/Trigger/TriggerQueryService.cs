using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService.Trigger;

public class TriggerQueryService : BaseQueryService, ITriggerQueryService
{
    private readonly IMongoCollection<TriggerDto> _collection;
    private readonly ILogger<TriggerQueryService> _logger;

    public TriggerQueryService(IMongoDatabase mongoDatabase, ILogger<TriggerQueryService> logger) : base(mongoDatabase)
    {
        _collection = mongoDatabase.GetCollection<TriggerDto>(TriggerDto.GetCollectionName());
        _logger = logger;
    }

    public async Task<List<TriggerEntity>> GetAllTriggersAsync()
    {
        try
        {
            var result = await _collection.Find(x => true).ToListAsync();
            return result is null ? [] : result.Select(x => x.ToDomain()).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all triggers");
            return [];
        }
    }

    public async Task<List<TriggerEntity>> GetAllTriggersByExternalSystemIdAsync(int externalSystemId)
    {
        try
        {
            var filter = Builders<TriggerDto>.Filter.Eq(x => x.ExternalSystemId, externalSystemId);
            var result = await _collection.Find(filter).ToListAsync();
            return result is null ? [] : result.Select(x => x.ToDomain()).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all triggers by external system id");
            return [];
        }
    }

    public async Task<List<TriggerEntity>> GetTriggersByTrackEventDirAsync(
        string track, Direction direction, string eventoId)
    {
        try
        {
            var filter = Builders<TriggerDto>.Filter.And(
                Builders<TriggerDto>.Filter.Eq(x => x.TrackDeno, track),
                Builders<TriggerDto>.Filter.Eq(x => x.Direction, direction.ToString()),
                Builders<TriggerDto>.Filter.Eq(x => x.ExternalSystemEventType, eventoId)
            );

            var dtos = await _collection.Find(filter).ToListAsync();
            return dtos.Select(x => x.ToDomain()).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving triggers by track/event/dir");
            return [];
        }
    }
}