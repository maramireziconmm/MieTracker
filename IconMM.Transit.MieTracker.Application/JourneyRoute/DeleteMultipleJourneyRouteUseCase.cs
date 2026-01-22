using IconMM.Transit.MieTracker.Domain.Application.JourneyRoute;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;

namespace IconMM.Transit.MieTracker.Application.JourneyRoute;

public class DeleteMultipleJourneyRouteUseCase : IDeleteMultipleJourneyRouteUseCase
{
    private readonly IJourneyRouteRepository _journeyRouteRepository;

    public DeleteMultipleJourneyRouteUseCase(IJourneyRouteRepository journeyRouteRepository)
    {
        _journeyRouteRepository = journeyRouteRepository;
    }

    public async Task<bool> ExecuteAsync(List<JourneyRouteEntity> entities)
    {
        return await _journeyRouteRepository.DeleteMultiple(entities);
    }
}