using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.TrainRoute;

public interface IGetAllTrainRouteByTechnicalKeyUseCase
{
    Task<List<TrainRouteEntity>?> ExecuteAsync(string technicalKey);
}