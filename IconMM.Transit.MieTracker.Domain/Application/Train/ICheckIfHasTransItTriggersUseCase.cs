using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Application.Train;

public interface ICheckIfHasTransItTriggersUseCase
{
    Task<List<TriggerEntity>> ExecuteAsync(string trackDeno, Direction direction, bool flag);
}