using IconMM.Transit.MieTracker.Domain.Application.Journey;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.Journey;

public class GetAllJourneyFromMieTrackingUseCase : IGetAllJourneyFromMieTrackingUseCase
{
    private readonly IJourneyQueryService _journeyQueryService;

    public GetAllJourneyFromMieTrackingUseCase(IJourneyQueryService journeyQueryService)
    {
        _journeyQueryService = journeyQueryService;
    }

    public async Task<List<JourneyEntity>> ExecuteAsync()
    {
        return await _journeyQueryService.GetAllAsync();
    }
}