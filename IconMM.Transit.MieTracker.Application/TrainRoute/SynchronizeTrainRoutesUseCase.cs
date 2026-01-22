using IconMM.Transit.MieTracker.Domain.Application.DataSynchronization;
using IconMM.Transit.MieTracker.Domain.Application.TrainRoute;
using IconMM.Transit.MieTracker.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.TrainRoute;

public class SynchronizeTrainRoutesUseCase : ISynchronizeTrainRoutesUseCase
{
    private readonly IDeleteMultipleTrainRouteUseCase _deleteMultipleTrainRouteUseCase;
    private readonly IGetAllStreamTrainRoutesFromMieTrackingUseCase _getAllStreamTrainRoutesFromMieTrackingUseCase;
    private readonly IGetAllStreamTrainRoutesFromTransitUseCase _getAllStreamTrainRoutesFromTransitUseCase;
    private readonly ILogger<SynchronizeTrainRoutesUseCase> _logger;
    private readonly IUpsertMultipleTrainRouteUseCase _upsertMultipleTrainRouteUseCase;
    private readonly int _batchSizeTrainRoutesFromMieTracking;
    private readonly int _batchSizeTrainRoutesFromTransIt;

    public SynchronizeTrainRoutesUseCase(IDeleteMultipleTrainRouteUseCase deleteMultipleTrainRouteUseCase,
        IGetAllStreamTrainRoutesFromTransitUseCase getAllStreamTrainRoutesFromTransitUseCase,
        IUpsertMultipleTrainRouteUseCase upsertMultipleTrainRouteUseCase,
        ILogger<SynchronizeTrainRoutesUseCase> logger,
        IGetAllStreamTrainRoutesFromMieTrackingUseCase getAllStreamTrainRoutesFromMieTrackingUseCase,
        IConfiguration config) 
    {
        _deleteMultipleTrainRouteUseCase = deleteMultipleTrainRouteUseCase;
        _getAllStreamTrainRoutesFromTransitUseCase = getAllStreamTrainRoutesFromTransitUseCase;
        _upsertMultipleTrainRouteUseCase = upsertMultipleTrainRouteUseCase;
        _logger = logger;
        _getAllStreamTrainRoutesFromMieTrackingUseCase = getAllStreamTrainRoutesFromMieTrackingUseCase;
        _batchSizeTrainRoutesFromMieTracking = int.Parse(config["DomainConfiguration:StreamDataBatchSize:TrainRoutesFromMieTracking"]!);
        _batchSizeTrainRoutesFromTransIt = int.Parse(config["DomainConfiguration:StreamDataBatchSize:TrainRoutesFromTransIt"]!);
    }

    public async Task ExecuteAsync()
    {
        _logger.LogInformation("Train routes synchronization started");
        
        var mieTracking = new List<TrainRouteEntity>();
        await foreach (var entity in _getAllStreamTrainRoutesFromMieTrackingUseCase.ExecuteAsync(_batchSizeTrainRoutesFromMieTracking))
            mieTracking.Add(entity);

        // Indexamos Mongo por TechnicalKey
        // Si puede haber duplicados, mejor usar ToLookup y resolver colisiones.
        var mieByKey = mieTracking
            .Where(x => !string.IsNullOrWhiteSpace(x.TechnicalKey))
            .ToDictionary(x => x.ExternalId);

        var mieExternalIds = mieByKey.Keys.ToHashSet();

        mieTracking.Clear();

        const int processBatchSize = 10_000;
        var toUpsert = new List<TrainRouteEntity>(processBatchSize);

        var created = 0;
        var updated = 0;

        await foreach (var t in _getAllStreamTrainRoutesFromTransitUseCase.ExecuteAsync(_batchSizeTrainRoutesFromTransIt))
        {
            mieExternalIds.Remove(t.ExternalId);

            if (!mieByKey.TryGetValue(t.ExternalId, out var m))
            {
                // Create
                toUpsert.Add(t);
                created++;
            }
            else if (m.GenerateHash("Id") != t.GenerateHash("Id"))
            {
                // Update (comparación barata)
                // Copiamos el Id para que sea update en mongo
                t.Id = m.Id;
                toUpsert.Add(t);
                updated++;
            }

            if (toUpsert.Count < processBatchSize) continue;

            await _upsertMultipleTrainRouteUseCase.ExecuteAsync(toUpsert);
            _logger.LogInformation("Processed batch: {Count} upserts", toUpsert.Count);
            toUpsert.Clear();
            toUpsert.TrimExcess();
        }

        // Comprobamos si queda algo por upsert
        if (toUpsert.Count > 0) await _upsertMultipleTrainRouteUseCase.ExecuteAsync(toUpsert);

        // Delete: los que están en mongo pero no aparecen en transit
        var toDelete = mieByKey
            .Where(m => mieExternalIds.Contains(m.Key))
            .Select(x => x.Value)
            .ToList();

        if (toDelete.Count > 0) await _deleteMultipleTrainRouteUseCase.ExecuteAsync(toDelete);

        // Liberar memoria
        mieByKey.Clear();
        mieExternalIds.Clear();
        toUpsert.Clear();
        toDelete.Clear();

        _logger.LogInformation(
            "{Created} created | {Updated} updated | {Deleted} deleted", created, updated, toDelete.Count);
    }
}