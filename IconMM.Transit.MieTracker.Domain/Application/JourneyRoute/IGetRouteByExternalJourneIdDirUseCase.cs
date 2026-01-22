using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Application.JourneyRoute;

public interface IGetRouteByExternalJourneIdDirUseCase
{
    Task<List<JourneyRouteEntity>> ExecuteAsync(int externalJourneyId, Direction direction);
}