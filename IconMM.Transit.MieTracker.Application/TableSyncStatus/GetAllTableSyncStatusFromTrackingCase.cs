using IconMM.Transit.MieTracker.Domain.Application.TableSyncStatus;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.TableSyncStatus;

public class GetAllTableSyncStatusFromTrackingCase : IGetAllTableSyncStatusFromTrackingCase
{
    private readonly ITableSyncStatusQueryService _tableSyncStatusQueryService;

    public GetAllTableSyncStatusFromTrackingCase(ITableSyncStatusQueryService tableSyncStatusQueryService)
    {
        _tableSyncStatusQueryService = tableSyncStatusQueryService;
    }

    public async Task<List<TableSyncStatusEntity>> ExecuteAsync()
    {
        return await _tableSyncStatusQueryService.GetAllAsync();
    }
}