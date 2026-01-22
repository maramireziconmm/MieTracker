using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Triggers;

public interface IGetTriggersByExternalSystemIdUseCase
{
    Task<List<TriggerEntity>> ExecuteAsync(int externalSystemId);
}