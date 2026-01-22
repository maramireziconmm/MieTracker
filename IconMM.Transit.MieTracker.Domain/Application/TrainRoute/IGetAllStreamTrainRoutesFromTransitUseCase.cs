using IconMM.Transit.MieTracker.Domain.Configuration;
using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.TrainRoute;

public interface IGetAllStreamTrainRoutesFromTransitUseCase
{
    IAsyncEnumerable<TrainRouteEntity> ExecuteAsync(int batchSize = 10_000);
}