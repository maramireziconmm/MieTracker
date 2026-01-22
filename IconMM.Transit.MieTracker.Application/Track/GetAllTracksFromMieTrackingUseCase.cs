using IconMM.Transit.MieTracker.Domain.Application.Track;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.Track;

public class GetAllTracksFromMieTrackingUseCase : IGetAllTracksFromMieTrackingUseCase
{
    private readonly ITrackQueryService _trackQueryService;

    public GetAllTracksFromMieTrackingUseCase(ITrackQueryService trackQueryService)
    {
        _trackQueryService = trackQueryService;
    }

    public async Task<List<TrackEntity>> ExecuteAsync()
    {
        return await _trackQueryService.GetAllAsync();
    }
}