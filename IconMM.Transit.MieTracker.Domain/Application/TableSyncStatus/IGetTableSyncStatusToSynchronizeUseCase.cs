using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.TableSyncStatus;

public interface IGetTableSyncStatusToSynchronizeUseCase
{
    Task<List<TableSyncStatusEntity>> ExecuteAsync();
}