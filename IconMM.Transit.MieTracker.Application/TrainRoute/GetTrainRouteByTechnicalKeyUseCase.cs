using IconMM.Transit.MieTracker.Domain.Application.TrainRoute;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.TrainRoute;

public class GetAllTrainRouteByTechnicalKeyUseCase : IGetAllTrainRouteByTechnicalKeyUseCase
{
    private readonly ITrainRouteQueryService _trainRouteQueryService;

    public GetAllTrainRouteByTechnicalKeyUseCase(ITrainRouteQueryService trainRouteQueryService)
    {
        _trainRouteQueryService = trainRouteQueryService;
    }

    public Task<List<TrainRouteEntity>?> ExecuteAsync(string technicalKey)
    {
        return _trainRouteQueryService.GetByTechnicalKeyAsync(technicalKey);
    }
}