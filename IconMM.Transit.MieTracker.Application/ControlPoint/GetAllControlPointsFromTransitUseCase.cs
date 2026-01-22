using IconMM.Transit.MieTracker.Domain.Application.ControlPoint;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.ControlPoint;

public class GetAllControlPointsFromTransitUseCase : IGetAllControlPointsFromTransitUseCase
{
    private readonly IPuntoControlQueryService _puntoControlQueryService;

    public GetAllControlPointsFromTransitUseCase(IPuntoControlQueryService puntoControlQueryService)
    {
        _puntoControlQueryService = puntoControlQueryService;
    }

    public async Task<List<ControlPointEntity>> ExecuteAsync()
    {
        return await _puntoControlQueryService.GetAllAsync();
    }
}