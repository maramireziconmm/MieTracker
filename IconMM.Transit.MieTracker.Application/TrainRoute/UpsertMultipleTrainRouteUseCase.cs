using IconMM.Transit.MieTracker.Domain.Application.TrainRoute;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;

namespace IconMM.Transit.MieTracker.Application.TrainRoute;

public class UpsertMultipleTrainRouteUseCase : IUpsertMultipleTrainRouteUseCase
{
    private readonly ITrainRouteRepository _trainRouteRepository;

    public UpsertMultipleTrainRouteUseCase(ITrainRouteRepository trainRouteRepository)
    {
        _trainRouteRepository = trainRouteRepository;
    }

    public async Task<List<TrainRouteEntity>> ExecuteAsync(List<TrainRouteEntity> entities)
    {
        return await _trainRouteRepository.UpsertMultiple(entities);
    }
}