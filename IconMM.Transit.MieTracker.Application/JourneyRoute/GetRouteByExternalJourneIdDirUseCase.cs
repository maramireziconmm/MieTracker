using IconMM.Transit.MieTracker.Domain.Application.JourneyRoute;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.JourneyRoute;

public class GetRouteByExternalJourneIdDirUseCase : IGetRouteByExternalJourneIdDirUseCase
{
    private readonly IJourneyRouteQueryService _journeyRouteQueryService;

    public GetRouteByExternalJourneIdDirUseCase(IJourneyRouteQueryService journeyRouteQueryService)
    {
        _journeyRouteQueryService = journeyRouteQueryService;
    }

    public Task<List<JourneyRouteEntity>> ExecuteAsync(int externalJourneyId, Direction direction)
    {
        return _journeyRouteQueryService.GetRouteByExternalJourneyIdDir(externalJourneyId, direction);
    }
}