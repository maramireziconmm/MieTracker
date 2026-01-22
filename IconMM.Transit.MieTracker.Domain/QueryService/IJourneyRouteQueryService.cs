using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.QueryService;

public interface IJourneyRouteQueryService
{
    Task<List<JourneyRouteEntity>> GetAllAsync();

    Task<List<JourneyRouteEntity>> GetRouteByExternalJourneyIdDir(int externalJourneyId, Direction direction);
}