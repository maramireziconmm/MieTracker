using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.Track;

public class GetTrackByExternalDenominationUseCase
{
    private readonly ITrackQueryService _queryService;

    public GetTrackByExternalDenominationUseCase(ITrackQueryService queryService)
    {
        _queryService = queryService;
    }

    public async Task<TrackEntity?> ExecuteAsync(string externalDenomination)
    {
        return await _queryService.GetByDenominationAsync(externalDenomination);
    }
}