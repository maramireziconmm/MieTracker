using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.TableSyncStatus;

public interface IGetAllTableSyncStatusFromTransitUseCase
{
    Task<List<TableSyncStatusEntity>> ExecuteAsync();
}