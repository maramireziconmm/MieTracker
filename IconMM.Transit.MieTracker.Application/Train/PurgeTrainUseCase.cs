using IconMM.Transit.MieTracker.Domain.Application.TempTrain;
using IconMM.Transit.MieTracker.Domain.Application.Train;
using IconMM.Transit.MieTracker.Domain.Application.TrainRoute;
using IconMM.Transit.MieTracker.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.Train;

public class PurgeTrainUseCase : IPurgeTrainUseCase
{
    private readonly IDeleteMultipleTrainRouteUseCase _deleteMultipleTrainRouteUseCase;
    private readonly IDeleteMultipleTrainUseCase _deleteMultipleTrainUseCase;
    private readonly IDeleteTempTrainUseCase _deleteTempTrainUseCase;
    private readonly IGetAllTrainRouteByExternalTrainIdUseCase _getTrainRouteByExternalTrainIdUseCase;

    private readonly ILogger<PurgeTrainUseCase> _logger;

    public PurgeTrainUseCase(IDeleteTempTrainUseCase deleteTempTrainUseCase,
        IDeleteMultipleTrainRouteUseCase deleteMultipleTrainRouteUseCase,
        IGetAllTrainRouteByExternalTrainIdUseCase getTrainRouteByExternalTrainIdUseCase,
        ILogger<PurgeTrainUseCase> logger, IDeleteMultipleTrainUseCase deleteMultipleTrainUseCase)
    {
        _deleteTempTrainUseCase = deleteTempTrainUseCase;
        _deleteMultipleTrainRouteUseCase = deleteMultipleTrainRouteUseCase;
        _getTrainRouteByExternalTrainIdUseCase = getTrainRouteByExternalTrainIdUseCase;
        _logger = logger;
        _deleteMultipleTrainUseCase = deleteMultipleTrainUseCase;
    }

    public async Task ExecuteAsync(TempTrainEntity tempTrain, TrainEntity train)
    {
        await _deleteTempTrainUseCase.ExecuteAsync(tempTrain);
        _logger.LogInformation("Temp Train {TrainId} deleted", tempTrain.TechnicalKey);
        await _deleteMultipleTrainUseCase.ExecuteAsync([train]);
        _logger.LogInformation("Train {TrainId} deleted", train.TechnicalKey);
        var trainRoutes = await _getTrainRouteByExternalTrainIdUseCase.ExecuteAsync(train.ExternalId);
        if (trainRoutes != null)
        {
            await _deleteMultipleTrainRouteUseCase.ExecuteAsync(trainRoutes);
            _logger.LogInformation("TrainRoutes for Train {TrainId} deleted",
                train.TechnicalKey);
        }
    }
}