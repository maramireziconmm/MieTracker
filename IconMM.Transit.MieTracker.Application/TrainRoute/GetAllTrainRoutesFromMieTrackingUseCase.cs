using IconMM.Transit.MieTracker.Domain.Application.TrainRoute;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.TrainRoute;

public class GetAllTrainRoutesFromMieTrackingUseCase : IGetAllTrainRoutesFromMieTrackingUseCase
{
    private readonly ITrainRouteQueryService _trainRouteQueryService;

    public GetAllTrainRoutesFromMieTrackingUseCase(ITrainRouteQueryService trainRouteQueryService)
    {
        _trainRouteQueryService = trainRouteQueryService;
    }

    public async Task<List<TrainRouteEntity>> ExecuteAsync()
    {
        return await _trainRouteQueryService.GetAllAsync();
    }
}