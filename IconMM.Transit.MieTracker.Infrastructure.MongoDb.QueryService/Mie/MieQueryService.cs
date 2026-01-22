using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService.Mie;

public class MieQueryService : BaseQueryService, IMieQueryService
{
    private readonly IMongoCollection<MieDto> _collection;
    private readonly ILogger<MieQueryService> _logger;

    // Constructor que recibe el logger y la base de datos
    public MieQueryService(IMongoDatabase mongoDatabase, ILogger<MieQueryService> logger) : base(mongoDatabase)
    {
        _logger = logger;
        _collection = MongoDatabase.GetCollection<MieDto>(MieDto.GetCollectionName());
    }

    public async Task<MieEntity?> GetMieConfigByNameAsync(string mieConfigName)
    {
        _logger.LogDebug("Buscando configuración de MIE con ID: {MieName}", mieConfigName);

        var result = await _collection.Find(x => x.Denomination == mieConfigName).FirstOrDefaultAsync();
        if (result == null)
        {
            _logger.LogWarning("No se encontró ninguna MIE con ID: {MieName}", mieConfigName);
            return null;
        }

        _logger.LogDebug("MIE encontrada: {Denomination}", result.Denomination);

        return result.ToDomain();
    }

    public async Task<List<MieEntity>> GetAllAsync()
    {
        var result = await _collection.Find(x => true).ToListAsync();

        return result is null ? [] : result.Select(x => x.ToDomain()).ToList();
    }

    public async Task<List<MieEntity>> GetMiesWithThirdPartyPublicationAsync()
    {
        _logger.LogDebug("Filtering MIEs with third-party publication");

        var filter = Builders<MieDto>.Filter.And(
            Builders<MieDto>.Filter.Exists("settings.ThirdPartyProtocol"),
            Builders<MieDto>.Filter.Ne("settings.ThirdPartyProtocol", ""),
            Builders<MieDto>.Filter.Ne("settings.ThirdPartyProtocol", BsonNull.Value)
        );


        var allDocuments = await _collection
            .Find(filter)
            .ToListAsync();


        var result = allDocuments
            .Select(x => x.ToDomain())
            .ToList();

        _logger.LogDebug("Retrieved {count} MIE(s).", result.Count);

        return result;
    }
}