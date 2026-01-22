using IconMM.Transit.MieTracker.Domain.Application.Triggers;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.Triggers;

public class GetAllTriggersFromTransItUseCase : IGetAllTriggersFromTransItUseCase
{
    private readonly IActionsExternalSystemService _actionsExternalSystemService;

    public GetAllTriggersFromTransItUseCase(IActionsExternalSystemService actionsExternalSystemService)
    {
        _actionsExternalSystemService = actionsExternalSystemService;
    }

    public async Task<List<TriggerEntity>> ExecuteAsync()
    {
        return await _actionsExternalSystemService.GetAllTriggersAsync();
    }
}