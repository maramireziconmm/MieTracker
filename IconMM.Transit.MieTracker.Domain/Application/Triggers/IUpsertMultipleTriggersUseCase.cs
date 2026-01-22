using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Triggers;

public interface IUpsertMultipleTriggersUseCase
{
    Task ExecuteAsync(List<TriggerEntity> entities);
}