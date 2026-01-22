using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Triggers;

public interface IDeleteMultipleTriggersUseCase
{
    Task<bool> ExecuteAsync(List<TriggerEntity> entities);
}