using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.JourneyRoute;

public interface IGetAllJourneyRoutesFromMieTrackingUseCase
{
    Task<List<JourneyRouteEntity>> ExecuteAsync();
}