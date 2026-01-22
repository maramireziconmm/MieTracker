using IconMM.Transit.MieTracker.Domain.Application.ControlPoint;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.ControlPoint;

public class GetControlPointByExternalIdUseCase : IGetControlPointByExternalIdUseCase
{
    private readonly IControlPointQueryService _controlPointQueryService;

    public GetControlPointByExternalIdUseCase(IControlPointQueryService controlPointQueryService)
    {
        _controlPointQueryService = controlPointQueryService;
    }

    public async Task<ControlPointEntity?> ExecuteAsync(int externalId)
    {
        return await _controlPointQueryService.GetByExternalIdAsync(externalId);
    }
}