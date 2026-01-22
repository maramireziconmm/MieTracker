using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Repository;

public interface ITriggerRepository
{
    // Task<List<TriggerEntity>> CreateMultiple(List<TriggerEntity> entities);
    Task<List<TriggerEntity>> UpsertMultiple(List<TriggerEntity> entities);
    Task<bool> DeleteMultiple(List<TriggerEntity> entities);
}