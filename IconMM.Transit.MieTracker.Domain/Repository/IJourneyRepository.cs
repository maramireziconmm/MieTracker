using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Repository;

public interface IJourneyRepository
{
    // Task<List<JourneyEntity>> CreateMultiple(List<JourneyEntity> entities);
    Task<List<JourneyEntity>> UpsertMultiple(List<JourneyEntity> entities);
    Task<bool> DeleteMultiple(List<JourneyEntity> entities);
}