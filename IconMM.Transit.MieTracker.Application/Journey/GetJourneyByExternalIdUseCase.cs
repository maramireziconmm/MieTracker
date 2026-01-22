using IconMM.Transit.MieTracker.Domain.Application.Journey;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.Journey;

public class GetJourneyByExternalIdUseCase : IGetJourneyByExternalIdUseCase
{
    private readonly IJourneyQueryService _journeyQueryService;

    public GetJourneyByExternalIdUseCase(IJourneyQueryService journeyQueryService)
    {
        _journeyQueryService = journeyQueryService;
    }

    public async Task<JourneyEntity?> ExecuteAsync(int externalId)
    {
        return await _journeyQueryService.GetByExternalSystemIdAsync(externalId);
    }
}