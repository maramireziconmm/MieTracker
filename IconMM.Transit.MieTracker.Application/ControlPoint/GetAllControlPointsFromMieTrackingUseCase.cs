using IconMM.Transit.MieTracker.Domain.Application.ControlPoint;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.ControlPoint;

public class GetAllControlPointsFromMieTrackingUseCase : IGetAllControlPointsFromMieTrackingUseCase
{
    private readonly IControlPointQueryService _controlPointQueryService;

    public GetAllControlPointsFromMieTrackingUseCase(IControlPointQueryService controlPointQueryService)
    {
        _controlPointQueryService = controlPointQueryService;
    }

    public async Task<List<ControlPointEntity>> ExecuteAsync()
    {
        return await _controlPointQueryService.GetAllAsync();
    }
}