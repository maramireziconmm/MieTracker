using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.TrainRoute;

public interface IDeleteMultipleTrainRouteUseCase
{
    Task<bool> ExecuteAsync(List<TrainRouteEntity> entities);
}