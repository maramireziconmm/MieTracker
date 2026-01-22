using IconMM.Transit.MieTracker.Domain.Application.Triggers;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;

namespace IconMM.Transit.MieTracker.Application.Triggers;

public class UpsertMultipleTriggersUseCase : IUpsertMultipleTriggersUseCase
{
    private readonly ITriggerRepository _triggerRepository;

    public UpsertMultipleTriggersUseCase(ITriggerRepository triggerRepository)
    {
        _triggerRepository = triggerRepository;
    }

    public async Task ExecuteAsync(List<TriggerEntity> entities)
    {
        await _triggerRepository.UpsertMultiple(entities);
    }
}