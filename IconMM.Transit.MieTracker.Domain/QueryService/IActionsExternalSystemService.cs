using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.QueryService;

public interface IActionsExternalSystemService
{
    Task<List<TriggerEntity>> GetAllTriggersAsync();
}