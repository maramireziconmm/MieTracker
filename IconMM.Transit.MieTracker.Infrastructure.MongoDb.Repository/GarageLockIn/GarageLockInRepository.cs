using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.Repository;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository.GarageLockIn;

public class GarageLockInRepository : BaseQueryService, IGarageLockInRepository
{
    private readonly IMongoCollection<GarageLockInDto> _collection;
    private readonly ILogger<GarageLockInRepository> _logger;


    public GarageLockInRepository(IMongoDatabase mongoDatabase,
        ILogger<GarageLockInRepository> logger) : base(mongoDatabase)
    {
        _logger = logger;
        _collection = MongoDatabase.GetCollection<GarageLockInDto>(GarageLockInDto.GetCollectionName());
    }

    public async Task DeleteByTecnicalKeyDirectionAsync(string tecnicalKey, Direction direction)
    {
        await _collection.DeleteOneAsync(x => x.TechnicalKey == tecnicalKey && x.Direction == (int)direction);
        _logger.LogInformation(
            "Garage lock in with tecnical key {TecnicalKey} and direction {Direction} deleted",
            tecnicalKey, direction);
    }
}