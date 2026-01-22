using IconMM.Transit.MieTracker.Domain.Application.TrainRoute;
using IconMM.Transit.MieTracker.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.TrainRoute;

public class UpdateTechnicalKeyByExternalTrainIdUseCase : IUpdateTechnicalKeyByExternalTrainIdUseCase
{
    private readonly IGetAllTrainRouteByExternalTrainIdUseCase _getAllTrainRouteByExternalTrainIdUseCase;
    private readonly ILogger<UpdateTechnicalKeyByExternalTrainIdUseCase> _logger;
    private readonly IUpsertMultipleTrainRouteUseCase _upsertMultipleTrainRouteUseCase;

    public UpdateTechnicalKeyByExternalTrainIdUseCase(IUpsertMultipleTrainRouteUseCase upsertMultipleTrainRouteUseCase,
        IGetAllTrainRouteByExternalTrainIdUseCase getAllTrainRouteByExternalTrainIdUseCase,
        ILogger<UpdateTechnicalKeyByExternalTrainIdUseCase> logger)
    {
        _upsertMultipleTrainRouteUseCase = upsertMultipleTrainRouteUseCase;
        _getAllTrainRouteByExternalTrainIdUseCase = getAllTrainRouteByExternalTrainIdUseCase;
        _logger = logger;
    }

    public async Task<List<TrainRouteEntity>?> ExecuteAsync(string oldTechnicalKey, string newTechnicalKey,
        int externalTrainId)
    {
        var trainRoutesEntities = await _getAllTrainRouteByExternalTrainIdUseCase.ExecuteAsync(externalTrainId);
        if (trainRoutesEntities is null)
        {
            _logger.LogWarning("Train routes with external train Id {ExternalTrainId} not found",
                externalTrainId);
            return null;
        }

        var entitiesToUpdate = new List<TrainRouteEntity>();

        foreach (var trainRoutesEntity in trainRoutesEntities)
        {
            if (trainRoutesEntity.TechnicalKey.Contains(newTechnicalKey))
            {
                _logger.LogInformation(
                    "Train {TrainName} contains the same technicalKey, skipping update...",
                    trainRoutesEntity.TechnicalKey);
                continue;
            }

            trainRoutesEntity.TechnicalKey = trainRoutesEntity.TechnicalKey
                .Replace(oldTechnicalKey, newTechnicalKey);

            entitiesToUpdate.Add(trainRoutesEntity);
        }

        if (entitiesToUpdate.Count == 0) return null;
        var updateTrainRoutes = await _upsertMultipleTrainRouteUseCase.ExecuteAsync(entitiesToUpdate);
        _logger.LogInformation("Train routes with technical key {TrainName} was {StatusUpdate}",
            oldTechnicalKey,
            updateTrainRoutes.Count == 0 ? "NOT updated" : $"successfully updated to {newTechnicalKey}");

        return updateTrainRoutes;
    }
}