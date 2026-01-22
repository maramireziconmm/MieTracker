using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.TrainRoute;

public interface IUpdateTechnicalKeyByExternalTrainIdUseCase
{
    Task<List<TrainRouteEntity>?> ExecuteAsync(string oldTechnicalKey, string newTechnicalKey, int externalTrainId);
}