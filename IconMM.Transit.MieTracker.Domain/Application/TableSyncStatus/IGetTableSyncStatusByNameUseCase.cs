using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.TableSyncStatus;

public interface IGetTableSyncStatusByNameUseCase
{
    Task<TableSyncStatusEntity?> ExecuteAsync(string name);
}