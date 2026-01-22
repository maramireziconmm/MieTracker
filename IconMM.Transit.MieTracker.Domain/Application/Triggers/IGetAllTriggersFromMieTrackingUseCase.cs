using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Triggers;

public interface IGetAllTriggersFromMieTrackingUseCase
{
    Task<List<TriggerEntity>> ExecuteAsync();
}