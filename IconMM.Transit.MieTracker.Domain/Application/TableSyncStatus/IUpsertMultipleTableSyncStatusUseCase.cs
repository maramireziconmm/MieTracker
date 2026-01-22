using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.TableSyncStatus;

public interface IUpsertMultipleTableSyncStatusUseCase
{
    Task<List<TableSyncStatusEntity>> ExecuteAsync(List<TableSyncStatusEntity> entities);
}