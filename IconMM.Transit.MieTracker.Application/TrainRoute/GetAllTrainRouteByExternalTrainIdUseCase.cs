using IconMM.Transit.MieTracker.Domain.Application.TrainRoute;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.TrainRoute;

public class GetAllTrainRouteByExternalTrainIdUseCase : IGetAllTrainRouteByExternalTrainIdUseCase
{
    private readonly ITrainRouteQueryService _trainRouteQueryService;

    public GetAllTrainRouteByExternalTrainIdUseCase(ITrainRouteQueryService trainRouteQueryService)
    {
        _trainRouteQueryService = trainRouteQueryService;
    }

    public async Task<List<TrainRouteEntity>?> ExecuteAsync(int externalTrainId)
    {
        return await _trainRouteQueryService.GetByExternalTrainId(externalTrainId);
    }
}