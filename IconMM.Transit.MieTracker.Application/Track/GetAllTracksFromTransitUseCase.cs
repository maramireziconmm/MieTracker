using IconMM.Transit.MieTracker.Domain.Application.Track;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.Track;

public class GetAllTracksFromTransitUseCase : IGetAllTracksFromTransitUseCase
{
    private readonly ISistemasExternosElementosQueryService _sistemasExternosElementosQueryService;

    public GetAllTracksFromTransitUseCase(ISistemasExternosElementosQueryService sistemasExternosElementosQueryService)
    {
        _sistemasExternosElementosQueryService = sistemasExternosElementosQueryService;
    }

    public async Task<List<TrackEntity>> ExecuteAsync()
    {
        return await _sistemasExternosElementosQueryService.GetAllAsync();
    }
}