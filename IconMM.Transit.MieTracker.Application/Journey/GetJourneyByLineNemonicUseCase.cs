using IconMM.Transit.MieTracker.Domain.Application.Journey;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.Journey;

public class GetJourneyByLineNemonicUseCase : IGetJourneyByLineNemonicUseCase
{
    private readonly IJourneyQueryService _journeyQueryService;

    public GetJourneyByLineNemonicUseCase(IJourneyQueryService journeyQueryService)
    {
        _journeyQueryService = journeyQueryService;
    }

    public async Task<List<JourneyEntity>?> ExecuteAsync(string lineNemonic, JourneyType journeyType)
    {
        return await _journeyQueryService.GetByLineNemonicAdnJourneyTypeAsync(lineNemonic);
    }
}