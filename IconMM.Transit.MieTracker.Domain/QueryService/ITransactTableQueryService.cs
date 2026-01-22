using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.QueryService;

public interface ITransactTableQueryService
{
    Task<List<TableSyncStatusEntity>> GetAllAsync();
}