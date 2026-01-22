using IconMM.Transit.MieTracker.Domain.Application.Train;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.Train;

public class CheckIfHasTransItTriggersUseCase : ICheckIfHasTransItTriggersUseCase
{
    private readonly ITriggerQueryService _triggerQueryService;
    private ExternalEventType _externalEventType;


    public CheckIfHasTransItTriggersUseCase(ITriggerQueryService triggerQueryService)
    {
        _triggerQueryService = triggerQueryService;
        _externalEventType = ExternalEventType.Unknown;
    }

    public async Task<List<TriggerEntity>> ExecuteAsync(string trackDeno, Direction direction, bool flag)
    {
        _externalEventType = flag switch
        {
            true => ExternalEventType.Ocupacion,
            false => ExternalEventType.Liberacion
        };
        var triggerslist =
            await _triggerQueryService.GetTriggersByTrackEventDirAsync(trackDeno, direction,
                _externalEventType.ToString());
        return triggerslist;
    }
}