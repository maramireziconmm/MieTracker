using IconMM.Transit.MieTracker.Domain.Application.Train;
using IconMM.Transit.MieTracker.Domain.Application.TrainRoute;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.TrainRoute;

public class GetListByTechnicalKeyAndControlPointNemonicUseCase : IGetListByTechnicalKeyAndControlPointNemonicUseCase
{
    private readonly ITrainRouteQueryService _trainRouteQueryService;
    private readonly IGetTrainByTechnicalKeyAndDirUseCase _getTrainByTechnicalKeyAndDirUseCase;

    public GetListByTechnicalKeyAndControlPointNemonicUseCase(
        IGetTrainByTechnicalKeyAndDirUseCase getTrainByTechnicalKeyAndDirUseCase,
        ITrainRouteQueryService trainRouteQueryService)
    {
        _getTrainByTechnicalKeyAndDirUseCase = getTrainByTechnicalKeyAndDirUseCase;
        _trainRouteQueryService = trainRouteQueryService;
    }

    public async Task<List<TrainRouteEntity>> ExecuteAsync(string technicalKey, string controlPointNemonic, Direction direction)
    {
        // Obtenemos el tren
        var trainEntity = await _getTrainByTechnicalKeyAndDirUseCase.ExecuteAsync(technicalKey, direction);
        if (trainEntity is null) return [];
        
        // Obtenemos la ruta del tren
        var trainRouteEntity = await _trainRouteQueryService
            .GetByControlPointNemonicAndTrainIdListAsync(controlPointNemonic, trainEntity.ExternalId);
        return trainRouteEntity;
    }
}