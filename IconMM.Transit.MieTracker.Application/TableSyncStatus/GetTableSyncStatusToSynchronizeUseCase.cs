using IconMM.Transit.MieTracker.Domain.Application.TableSyncStatus;
using IconMM.Transit.MieTracker.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.TableSyncStatus;

public class GetTableSyncStatusToSynchronizeUseCase : IGetTableSyncStatusToSynchronizeUseCase
{
    private readonly IGetAllTableSyncStatusFromTrackingCase _getAllTableSyncStatusFromTrackingCase;
    private readonly IGetAllTableSyncStatusFromTransitUseCase _getAllTableSyncStatusFromTransitUseCase;
    private readonly ILogger<GetTableSyncStatusToSynchronizeUseCase> _logger;

    public GetTableSyncStatusToSynchronizeUseCase(
        IGetAllTableSyncStatusFromTrackingCase getAllTableSyncStatusFromTrackingCase,
        IGetAllTableSyncStatusFromTransitUseCase getAllTableSyncStatusFromTransitUseCase,
        ILogger<GetTableSyncStatusToSynchronizeUseCase> logger)
    {
        _getAllTableSyncStatusFromTrackingCase = getAllTableSyncStatusFromTrackingCase;
        _getAllTableSyncStatusFromTransitUseCase = getAllTableSyncStatusFromTransitUseCase;
        _logger = logger;
    }

    public async Task<List<TableSyncStatusEntity>> ExecuteAsync()
    {
        var latestSyncStatus = await _getAllTableSyncStatusFromTransitUseCase.ExecuteAsync();
        var existingTableSyncStatusEntities = await _getAllTableSyncStatusFromTrackingCase.ExecuteAsync();
        var tableSyncStatusToUpsert = new List<TableSyncStatusEntity>();

        foreach (var tableSyncStatus in latestSyncStatus)
        {
            var existingTableSyncStatus = existingTableSyncStatusEntities
                .Find(x => x.TableName == tableSyncStatus.TableName);

            var shouldUpdate =
                existingTableSyncStatus is null || // no existe en Mongo
                existingTableSyncStatus.LastUpdate < tableSyncStatus.LastUpdate; // está desactualizado

            if (!shouldUpdate) continue;

            // Si no existe en mongo se crea una nueva entidad
            existingTableSyncStatus ??= new TableSyncStatusEntity
            {
                TableName = tableSyncStatus.TableName
            };

            existingTableSyncStatus.LastUpdate = tableSyncStatus.LastUpdate;
            tableSyncStatusToUpsert.Add(existingTableSyncStatus);
        }

        return tableSyncStatusToUpsert;
    }
}