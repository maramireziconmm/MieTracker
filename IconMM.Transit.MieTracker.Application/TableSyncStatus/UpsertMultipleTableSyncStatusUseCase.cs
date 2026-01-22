using IconMM.Transit.MieTracker.Domain.Application.TableSyncStatus;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.TableSyncStatus;

public class UpsertMultipleTableSyncStatusUseCase : IUpsertMultipleTableSyncStatusUseCase
{
    private readonly ILogger<UpsertMultipleTableSyncStatusUseCase> _logger;
    private readonly ITableSyncStatusRepository _tableSyncStatusRepository;

    public UpsertMultipleTableSyncStatusUseCase(ITableSyncStatusRepository tableSyncStatusRepository,
        ILogger<UpsertMultipleTableSyncStatusUseCase> logger)
    {
        _tableSyncStatusRepository = tableSyncStatusRepository;
        _logger = logger;
    }

    public async Task<List<TableSyncStatusEntity>> ExecuteAsync(List<TableSyncStatusEntity> entities)
    {
        var res = await _tableSyncStatusRepository.UpsertAsync(entities);
        _logger.LogInformation("{Count} updated", res.Count);
        return res;
    }
}