using IconMM.Transit.MieTracker.Domain.Application.Track;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.Track;

public class GetValidTrackByDenoAndDirUseCase : IGetValidTrackByDenoAndDirUseCase
{
    private readonly ITrackQueryService _trackQueryService;

    public GetValidTrackByDenoAndDirUseCase(ITrackQueryService trackQueryService)
    {
        _trackQueryService = trackQueryService;
    }

    public async Task<TrackEntity?> ExecuteAsync(string deno, Direction direction)
    {
        return await _trackQueryService.GetByDenominationAndDirectionAsync(deno, direction);
    }
    //TODO En el futuro podriamos filtar por tipo, por ejemplocv trayecto, cv control point etc
}