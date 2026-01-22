using IconMM.Transit.MieTracker.Domain.Application.Journey;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;

namespace IconMM.Transit.MieTracker.Application.Journey;

public class DeleteMultipleJourneyUseCase : IDeleteMultipleJourneyUseCase
{
    private readonly IJourneyRepository _journeyRepository;

    public DeleteMultipleJourneyUseCase(IJourneyRepository journeyRepository)
    {
        _journeyRepository = journeyRepository;
    }

    public async Task<bool> ExecuteAsync(List<JourneyEntity> entities)
    {
        return await _journeyRepository.DeleteMultiple(entities);
    }
}