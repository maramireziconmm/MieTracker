using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.JourneyRoute;

public interface IGetAllJourneyRoutesFromTransitUseCase
{
    Task<List<JourneyRouteEntity>> ExecuteAsync();
}