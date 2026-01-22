using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.TrainRoute;

public interface IGetAllTrainRoutesFromMieTrackingUseCase
{
    Task<List<TrainRouteEntity>> ExecuteAsync();
}