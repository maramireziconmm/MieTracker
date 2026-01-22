using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.TrainRoute;

public interface IGetAllStreamTrainRoutesFromMieTrackingUseCase
{
    IAsyncEnumerable<TrainRouteEntity> ExecuteAsync(int batchSize = 10_000);
}