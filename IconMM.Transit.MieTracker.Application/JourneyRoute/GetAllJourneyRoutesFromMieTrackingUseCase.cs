using IconMM.Transit.MieTracker.Domain.Application.JourneyRoute;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.JourneyRoute;

public class GetAllJourneyRoutesFromMieTrackingUseCase : IGetAllJourneyRoutesFromMieTrackingUseCase
{
    private readonly IJourneyRouteQueryService _journeyRouteQueryService;

    public GetAllJourneyRoutesFromMieTrackingUseCase(IJourneyRouteQueryService journeyRouteQueryService)
    {
        _journeyRouteQueryService = journeyRouteQueryService;
    }

    public async Task<List<JourneyRouteEntity>> ExecuteAsync()
    {
        return await _journeyRouteQueryService.GetAllAsync();
    }
}