using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.TrainRoute;

public interface IGetAllTrainRoutesFromTransitUseCase
{
    Task<List<TrainRouteEntity>> ExecuteAsync();
}