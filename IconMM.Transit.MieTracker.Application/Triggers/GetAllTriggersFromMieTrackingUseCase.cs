using IconMM.Transit.MieTracker.Domain.Application.Triggers;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.Triggers;

public class GetAllTriggersFromMieTrackingUseCase : IGetAllTriggersFromMieTrackingUseCase
{
    private readonly ITriggerQueryService _triggerQueryService;

    public GetAllTriggersFromMieTrackingUseCase(ITriggerQueryService triggerQueryService)
    {
        _triggerQueryService = triggerQueryService;
    }

    public async Task<List<TriggerEntity>> ExecuteAsync()
    {
        return await _triggerQueryService.GetAllTriggersAsync();
    }
}