using IconMM.Transit.MieTracker.Domain.Application.Triggers;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;

namespace IconMM.Transit.MieTracker.Application.Triggers;

public class DeleteMultipleTriggersUseCase : IDeleteMultipleTriggersUseCase
{
    private readonly ITriggerRepository _triggerRepository;

    public DeleteMultipleTriggersUseCase(ITriggerRepository triggerRepository)
    {
        _triggerRepository = triggerRepository;
    }

    public async Task<bool> ExecuteAsync(List<TriggerEntity> entities)
    {
        return await _triggerRepository.DeleteMultiple(entities);
    }
}