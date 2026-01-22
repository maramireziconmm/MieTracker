using IconMM.Transit.MieTracker.Domain.Application.Train;
using IconMM.Transit.MieTracker.Domain.Application.TrainRoute;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.TrainRoute;

public class GetByTechnicalKeyAndControlPointNemonicUseCase : IGetByTechnicalKeyAndControlPointNemonicUseCase
{
    private readonly ITrainRouteQueryService _trainRouteQueryService;
    private readonly IGetTrainByTechnicalKeyAndDirUseCase _getTrainByTechnicalKeyAndDirUseCase;

    public GetByTechnicalKeyAndControlPointNemonicUseCase(
        IGetTrainByTechnicalKeyAndDirUseCase getTrainByTechnicalKeyAndDirUseCase,
        ITrainRouteQueryService trainRouteQueryService)
    {
        _getTrainByTechnicalKeyAndDirUseCase = getTrainByTechnicalKeyAndDirUseCase;
        _trainRouteQueryService = trainRouteQueryService;
    }

    public async Task<TrainRouteEntity?> ExecuteAsync(string technicalKey, string controlPointNemonic, Direction direction)
    {
        // Obtenemos el tren
        var trainEntity = await _getTrainByTechnicalKeyAndDirUseCase.ExecuteAsync(technicalKey, direction);
        if (trainEntity is null) return null;
        
        // Obtenemos la ruta del tren
        var trainRouteEntity = await _trainRouteQueryService
            .GetByControlPointNemonicAndTrainIdAsync(controlPointNemonic, trainEntity.ExternalId);
        return trainRouteEntity;
    }
}