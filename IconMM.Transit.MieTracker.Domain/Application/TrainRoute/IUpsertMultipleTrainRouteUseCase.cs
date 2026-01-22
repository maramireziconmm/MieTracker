using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.TrainRoute;

public interface IUpsertMultipleTrainRouteUseCase
{
    Task<List<TrainRouteEntity>> ExecuteAsync(List<TrainRouteEntity> entities);
}