using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.JourneyRoute;

public interface IUpsertMultipleJourneyRouteUseCase
{
    Task<List<JourneyRouteEntity>> ExecuteAsync(List<JourneyRouteEntity> entities);
}