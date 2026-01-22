using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.TrainRoute;

public interface IGetAllTrainRouteByExternalTrainIdUseCase
{
    Task<List<TrainRouteEntity>?> ExecuteAsync(int externalTrainId);
}