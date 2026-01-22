using IconMM.Transit.MieTracker.Domain.Application.TrainRoute;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Repository;

namespace IconMM.Transit.MieTracker.Application.TrainRoute;

public class DeleteMultipleTrainRouteUseCase : IDeleteMultipleTrainRouteUseCase
{
    private readonly ITrainRouteRepository _trainRouteRepository;

    public DeleteMultipleTrainRouteUseCase(ITrainRouteRepository trainRouteRepository)
    {
        _trainRouteRepository = trainRouteRepository;
    }

    public async Task<bool> ExecuteAsync(List<TrainRouteEntity> entities)
    {
        return await _trainRouteRepository.DeleteMultiple(entities);
    }
}