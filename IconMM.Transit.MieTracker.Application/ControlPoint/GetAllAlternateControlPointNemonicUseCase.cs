using IconMM.Transit.MieTracker.Domain.Application.ControlPoint;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.ControlPoint;

public class GetAllAlternateControlPointNemonicUseCase : IGetAllAlternateControlPointNemonicUseCase
{
    private readonly ISistemasExternosPuntosControlNemonicosQueryService
        _sistemasExternosPuntosControlNemonicosQueryService;

    public GetAllAlternateControlPointNemonicUseCase(
        ISistemasExternosPuntosControlNemonicosQueryService sistemasExternosPuntosControlNemonicosQueryService)
    {
        _sistemasExternosPuntosControlNemonicosQueryService = sistemasExternosPuntosControlNemonicosQueryService;
    }

    public IAsyncEnumerable<(int ControlPointId, string[] Nemonics)> ExecuteAsync()
    {
        return _sistemasExternosPuntosControlNemonicosQueryService.GetAllStreamAsync();
    }
}