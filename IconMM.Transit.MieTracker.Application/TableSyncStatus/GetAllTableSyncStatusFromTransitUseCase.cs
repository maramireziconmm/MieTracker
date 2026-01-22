using IconMM.Transit.MieTracker.Domain.Application.TableSyncStatus;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.TableSyncStatus;

public class GetAllTableSyncStatusFromTransitUseCase : IGetAllTableSyncStatusFromTransitUseCase
{
    private readonly ITransactTableQueryService _transactTableQueryService;

    public GetAllTableSyncStatusFromTransitUseCase(ITransactTableQueryService transactTableQueryService)
    {
        _transactTableQueryService = transactTableQueryService;
    }

    public async Task<List<TableSyncStatusEntity>> ExecuteAsync()
    {
        return await _transactTableQueryService.GetAllAsync();
    }
}