using IconMM.Transit.MieTracker.Domain.Application.TrainRoute;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.TrainRoute;

public class GetAllStreamTrainRoutesFromMieTrackingUseCase : IGetAllStreamTrainRoutesFromMieTrackingUseCase
{
    private readonly ITrainRouteQueryService _trainRouteQueryService;

    public GetAllStreamTrainRoutesFromMieTrackingUseCase(ITrainRouteQueryService trainRouteQueryService)
    {
        _trainRouteQueryService = trainRouteQueryService;
    }

    public IAsyncEnumerable<TrainRouteEntity> ExecuteAsync(int batchSize = 10_000)
    {
        return _trainRouteQueryService.GetAllStreamAsync(batchSize);
    }
}