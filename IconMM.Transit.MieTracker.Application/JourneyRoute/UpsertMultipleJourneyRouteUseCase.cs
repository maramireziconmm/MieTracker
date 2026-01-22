using IconMM.Transit.MieTracker.Domain.Application.JourneyRoute;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;

namespace IconMM.Transit.MieTracker.Application.JourneyRoute;

public class UpsertMultipleJourneyRouteUseCase : IUpsertMultipleJourneyRouteUseCase
{
    private readonly IJourneyRouteRepository _journeyRouteRepository;

    public UpsertMultipleJourneyRouteUseCase(IJourneyRouteRepository journeyRouteRepository)
    {
        _journeyRouteRepository = journeyRouteRepository;
    }

    public async Task<List<JourneyRouteEntity>> ExecuteAsync(List<JourneyRouteEntity> entities)
    {
        return await _journeyRouteRepository.UpsertMultiple(entities);
    }
}