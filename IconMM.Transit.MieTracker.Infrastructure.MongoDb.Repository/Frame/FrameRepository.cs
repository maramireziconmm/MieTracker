using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
using MongoDB.Driver;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.Repository.Frame;

public class FrameRepository : BaseQueryService, IFrameRepository
{
    private readonly IMongoCollection<FrameDto> _diaryFrames;
    private readonly IMongoCollection<FrameDto> _historyFrames;
    private readonly ILogger<FrameRepository> _logger;
    private readonly IMongoCollection<FrameDto> _processedFrames;

    public FrameRepository(IMongoDatabase mongoDatabase, ILogger<FrameRepository> logger) : base(mongoDatabase)
    {
        _logger = logger;
        _diaryFrames = GetCollection<FrameDto>("Diary_frames");
        _historyFrames = GetCollection<FrameDto>("History_frames");
        _processedFrames = GetCollection<FrameDto>("Processed_frames");
    }

    //Insertamos en la coleccion Diary
    public async Task<FrameEntity> CreateDiaryFrameAsync(FrameEntity frameEntity)
    {
        var document = frameEntity.ToDto();

        try
        {
            await _diaryFrames.InsertOneAsync(document);
            if (_logger.IsEnabled(LogLevel.Debug))
                _logger.LogDebug("Diary frame created");
        }
        catch (MongoWriteException mongoWriteException)
        {
            if (mongoWriteException.WriteError.Category == ServerErrorCategory.DuplicateKey)
                _logger.LogWarning(
                    "Duplicate diary entry detected! \n Message: {Message} | Hash: {Hash}", document.Content, document.Hash);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while creating diary frame");
        }

        return frameEntity;
    }

    public async Task<List<FrameEntity>> CreateMultipleDiaryFrameAsync(List<FrameEntity> frameEntities,
        CancellationToken ct = default)
    {
        // 0) Mapear a DTO
        var allDtos = frameEntities.Select(x => x.ToDto()).ToList();

        // 1) De-dup intra-batch por Hash (elige tu normalización si aplica)
        //    Si usas .NET 6+, puedes usar DistinctBy; aquí lo hago con GroupBy para compatibilidad.
        var batchUniqueDtos = allDtos
            .GroupBy(d => d.Hash, StringComparer.Ordinal) // usa Ordinal si el índice es binario
            .Select(g => g.First())
            .ToList();

        // Si no queda nada, devolvemos vacío
        if (batchUniqueDtos.Count == 0)
            return new List<FrameEntity>();

        // 2) Preguntar a BD qué hashes ya existen
        var hashes = batchUniqueDtos.Select(d => d.Hash).ToList();
        var existingHashes = await _diaryFrames
            .Find(Builders<FrameDto>.Filter.In(d => d.Hash, hashes))
            .Project(d => d.Hash)
            .ToListAsync(ct);

        var existingSet = new HashSet<string>(existingHashes, StringComparer.Ordinal);

        // 3) Filtrar a insertar (únicamente los que NO existen)
        var toInsert = batchUniqueDtos
            .Where(d => !existingSet.Contains(d.Hash))
            .ToList();

        if (toInsert.Count == 0)
        {
            // Nada nuevo que insertar
            if (_logger.IsEnabled(LogLevel.Debug))
                _logger.LogDebug("Skipped insert: {All} in batch, {Existing} already existed, {ToInsert} new.", 
                    batchUniqueDtos.Count, existingSet.Count, 0);
            return []; // o devuelve los ya existentes si lo prefieres
        }

        var options = new InsertManyOptions
        {
            IsOrdered = false, // continúa ante errores
            BypassDocumentValidation = true // opcional según tu modelo
        };

        try
        {
            await _diaryFrames.InsertManyAsync(toInsert, options, ct);

            if (_logger.IsEnabled(LogLevel.Debug))
                _logger.LogDebug(
                    "Inserted {Inserted} of {Batch} batch uniques (pre-filtered; avoided duplicates).", 
                    toInsert.Count, batchUniqueDtos.Count);

            return toInsert.Select(x => x.ToDomain()).ToList();
        }
        catch (MongoBulkWriteException<FrameDto> ex)
        {
            // Carrera: alguien insertó entre la consulta y el insert
            var duplicateErrors = ex.WriteErrors.Where(e => e.Category == ServerErrorCategory.DuplicateKey).ToList();
            var failedIdx = new HashSet<int>(ex.WriteErrors.Select(e => e.Index)); // índices respecto a 'toInsert'

            // Los realmente insertados en esta llamada
            var inserted = toInsert.Where((_, idx) => !failedIdx.Contains(idx)).ToList();

            if (duplicateErrors.Count > 0)
                foreach (var err in duplicateErrors)
                {
                    var dto = toInsert[err.Index];
                    _logger.LogWarning("Duplicate on race. Hash={Hash} Index={Idx} Code={Code} Msg={Msg}",
                        dto.Hash, err.Index, err.Code, err.Message);
                }

            var otherErrors = ex.WriteErrors.Where(e => e.Category != ServerErrorCategory.DuplicateKey).ToList();
            if (otherErrors.Count > 0)
                _logger.LogError(ex, "Non-duplicate errors in bulk insert: {Count}",
                    otherErrors.Count);

            return inserted.Select(x => x.ToDomain()).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while creating diary frames");
            return [];
        }
    }


    //Insertamos en la coleccion History
    public async Task<FrameEntity> CreateHistoryFrameAsync(FrameEntity frameEntity)
    {
        var document = frameEntity.ToDto();

        try
        {
            await _historyFrames.InsertOneAsync(document);
            if (_logger.IsEnabled(LogLevel.Debug))
                _logger.LogDebug("History frame created");
        }
        catch (MongoWriteException mongoWriteException)
        {
            if (mongoWriteException.WriteError.Category == ServerErrorCategory.DuplicateKey)
                _logger.LogWarning(
                    "Duplicate history entry detected! \n Message: {Message} | Hash: {Hash}",
                    document.Content, document.Hash);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while creating history frame");
        }

        return frameEntity;
    }

    public async Task<List<FrameEntity>> CreateMultipleHistoryFrameAsync(List<FrameEntity> frameEntities)
    {
        // 0) Mapear a DTO
        var allDtos = frameEntities.Select(x => x.ToDto()).ToList();

        // 1) De-dup intra-batch por Hash (elige tu normalización si aplica)
        //    Si usas .NET 6+, puedes usar DistinctBy; aquí lo hago con GroupBy para compatibilidad.
        var batchUniqueDtos = allDtos
            .GroupBy(d => d.Hash, StringComparer.Ordinal) // usa Ordinal si el índice es binario
            .Select(g => g.First())
            .ToList();

        // Si no queda nada, devolvemos vacío
        if (batchUniqueDtos.Count == 0)
            return new List<FrameEntity>();

        // 2) Preguntar a BD qué hashes ya existen
        var hashes = batchUniqueDtos.Select(d => d.Hash).ToList();
        var existingHashes = await _historyFrames
            .Find(Builders<FrameDto>.Filter.In(d => d.Hash, hashes))
            .Project(d => d.Hash)
            .ToListAsync();

        var existingSet = new HashSet<string>(existingHashes, StringComparer.Ordinal);

        // 3) Filtrar a insertar (únicamente los que NO existen)
        var toInsert = batchUniqueDtos
            .Where(d => !existingSet.Contains(d.Hash))
            .ToList();

        if (toInsert.Count == 0)
        {
            // Nada nuevo que insertar
            if (_logger.IsEnabled(LogLevel.Debug))
                _logger.LogDebug(
                    "Skipped insert: {All} in batch, {Existing} already existed, {ToInsert} new.",
                    batchUniqueDtos.Count, existingSet.Count, 0);
            return []; // o devuelve los ya existentes si lo prefieres
        }

        var options = new InsertManyOptions
        {
            IsOrdered = false, // continúa ante errores
            BypassDocumentValidation = true // opcional según tu modelo
        };

        try
        {
            await _historyFrames.InsertManyAsync(toInsert, options);

            if (_logger.IsEnabled(LogLevel.Debug))
                _logger.LogDebug(
                    "Inserted {Inserted} of {Batch} batch uniques (pre-filtered; avoided duplicates).",
                    toInsert.Count, batchUniqueDtos.Count);

            return toInsert.Select(x => x.ToDomain()).ToList();
        }
        catch (MongoBulkWriteException<FrameDto> ex)
        {
            // Carrera: alguien insertó entre la consulta y el insert
            var duplicateErrors = ex.WriteErrors.Where(e => e.Category == ServerErrorCategory.DuplicateKey).ToList();
            var failedIdx = new HashSet<int>(ex.WriteErrors.Select(e => e.Index)); // índices respecto a 'toInsert'

            // Los realmente insertados en esta llamada
            var inserted = toInsert.Where((_, idx) => !failedIdx.Contains(idx)).ToList();

            if (duplicateErrors.Count > 0)
                foreach (var err in duplicateErrors)
                {
                    var dto = toInsert[err.Index];
                    _logger.LogWarning("Duplicate on race. Hash={Hash} Index={Idx} Code={Code} Msg={Msg}",
                        dto.Hash, err.Index, err.Code, err.Message);
                }

            var otherErrors = ex.WriteErrors.Where(e => e.Category != ServerErrorCategory.DuplicateKey).ToList();
            if (otherErrors.Count > 0)
                _logger.LogError(ex, "Non-duplicate errors in bulk insert: {Count}",
                    otherErrors.Count);

            return inserted.Select(x => x.ToDomain()).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while creating diary frames");
            return [];
        }
    }

    //insertamos en la coleccion Processed
    public async Task<FrameEntity> CreateProcessedFrameAsync(FrameEntity frameEntity)
    {
        var document = frameEntity.ToDto();

        try
        {
            await _processedFrames.InsertOneAsync(document);
            _logger.LogInformation("Processed frame created");
        }
        catch (MongoWriteException mongoWriteException)
        {
            _logger.LogError(mongoWriteException, "Error while creating processed frame");
        }

        return frameEntity;
    }

    public async Task<bool> DeleteMultiple(List<FrameEntity> entities)
    {
        try
        {
            var validEntities = entities
                .Where(e => ObjectId.TryParse(e.Id, out _))
                .ToList();

            var ids = validEntities.Select(x => ObjectId.Parse(x.Id)).ToList();
            var filter = Builders<FrameDto>.Filter.In(x => x.Id, ids);
            await _processedFrames.DeleteManyAsync(filter);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting multiple train route");
            return false;
        }
    }

    public async Task<bool> DeleteOneAsync(FrameEntity entity)
    {
        // crea un método para eliminar un frame por su Id
        try
        {
            if (!ObjectId.TryParse(entity.Id, out var objectId))
            {
                _logger.LogWarning("Invalid ObjectId: {Id}", entity.Id);
                return false;
            }

            var filter = Builders<FrameDto>.Filter.Eq(x => x.Id, objectId);
            var result = await _processedFrames.DeleteOneAsync(filter);
            return result.DeletedCount > 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting frame");
            return false;
        }
    }
}