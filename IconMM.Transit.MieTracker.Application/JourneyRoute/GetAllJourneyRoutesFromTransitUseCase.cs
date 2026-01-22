using IconMM.Transit.MieTracker.Domain.Application.JourneyRoute;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.JourneyRoute;

public class GetAllJourneyRoutesFromTransitUseCase : IGetAllJourneyRoutesFromTransitUseCase
{
    private readonly ITrayectoRecorridoQueryService _trayectoRecorridoQueryService;

    public GetAllJourneyRoutesFromTransitUseCase(ITrayectoRecorridoQueryService trayectoRecorridoQueryService)
    {
        _trayectoRecorridoQueryService = trayectoRecorridoQueryService;
    }

    public async Task<List<JourneyRouteEntity>> ExecuteAsync()
    {
        return await _trayectoRecorridoQueryService.GetAllAsync();
    }
}