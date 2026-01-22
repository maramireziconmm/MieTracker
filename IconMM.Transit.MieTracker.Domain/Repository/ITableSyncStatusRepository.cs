using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Repository;

public interface ITableSyncStatusRepository
{
    Task<List<TableSyncStatusEntity>> UpsertAsync(List<TableSyncStatusEntity> entities);
}