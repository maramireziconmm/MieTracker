using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.QueryService;

public interface ITableSyncStatusQueryService
{
    Task<List<TableSyncStatusEntity>> GetAllAsync();
    Task<TableSyncStatusEntity?> GetByNameAsync(string name);
}