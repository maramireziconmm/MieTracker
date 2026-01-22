using IconMM.Transit.MieTracker.Domain.Application.TableSyncStatus;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.TableSyncStatus;

public class GetTableSyncStatusByNameUseCase : IGetTableSyncStatusByNameUseCase
{
    private readonly ITableSyncStatusQueryService _tableSyncStatusQueryService;

    public GetTableSyncStatusByNameUseCase(ITableSyncStatusQueryService tableSyncStatusQueryService)
    {
        _tableSyncStatusQueryService = tableSyncStatusQueryService;
    }

    public async Task<TableSyncStatusEntity?> ExecuteAsync(string name)
    {
        return await _tableSyncStatusQueryService.GetByNameAsync(name);
    }
}