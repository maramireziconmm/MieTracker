using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.JourneyRoute;

public interface IDeleteMultipleJourneyRouteUseCase
{
    Task<bool> ExecuteAsync(List<JourneyRouteEntity> entities);
}