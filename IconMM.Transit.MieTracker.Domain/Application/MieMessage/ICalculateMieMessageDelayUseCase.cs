using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Entities.Adif;

namespace IconMM.Transit.MieTracker.Domain.Application.MieMessage;

public interface ICalculateMieMessageDelayUseCase
{
    Task<List<MieMessageEntity>> ExecuteAsync(MieMessageEntity mieMessageEntity, List<TriggerEntity> triggerEntities);
}