using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Repository;

public interface IJourneyRouteRepository
{
    // Task<List<JourneyRouteEntity>> CreateMultiple(List<JourneyRouteEntity> entities);
    Task<List<JourneyRouteEntity>> UpsertMultiple(List<JourneyRouteEntity> entities);
    Task<bool> DeleteMultiple(List<JourneyRouteEntity> entities);
}