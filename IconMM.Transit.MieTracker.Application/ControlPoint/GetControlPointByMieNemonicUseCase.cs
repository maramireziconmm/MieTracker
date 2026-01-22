using IconMM.Transit.MieTracker.Domain.Application.ControlPoint;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.ControlPoint;

public class GetControlPointByMieNemonicUseCase : IGetControlPointByMieNemonicUseCase
{
    private readonly IControlPointQueryService _controlPointQueryService;

    public GetControlPointByMieNemonicUseCase(IControlPointQueryService controlPointQueryService)
    {
        _controlPointQueryService = controlPointQueryService;
    }

    public async Task<ControlPointEntity?> ExecuteAsync(string nemonic)
    {
        return await _controlPointQueryService.GetByMieNemonicAsync(nemonic);
    }
}