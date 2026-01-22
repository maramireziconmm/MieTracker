using IconMM.Transit.MieTracker.Domain.Application.Journey;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.Journey;

public class GetAllJourneyFromTransitUseCase : IGetAllJourneyFromTransitUseCase
{
    private readonly ITrayectoQueryService _trayectoQueryService;

    public GetAllJourneyFromTransitUseCase(ITrayectoQueryService trayectoQueryService)
    {
        _trayectoQueryService = trayectoQueryService;
    }

    public async Task<List<JourneyEntity>> ExecuteAsync()
    {
        return await _trayectoQueryService.GetAllAsync();
    }
}