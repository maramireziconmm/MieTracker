using IconMM.Transit.MieTracker.Domain.Application.Journey;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;

namespace IconMM.Transit.MieTracker.Application.Journey;

public class UpsertMultipleJourneyUseCase : IUpsertMultipleJourneyUseCase
{
    private readonly IJourneyRepository _journeyRepository;

    public UpsertMultipleJourneyUseCase(IJourneyRepository journeyRepository)
    {
        _journeyRepository = journeyRepository;
    }

    public async Task<List<JourneyEntity>> ExecuteAsync(List<JourneyEntity> entities)
    {
        return await _journeyRepository.UpsertMultiple(entities);
    }
}