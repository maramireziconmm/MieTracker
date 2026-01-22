using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Application.TrainRoute;

public interface ICreateTrainRouteUseCase
{
    Task<List<TrainRouteEntity>?> ExecuteAsync(string technicalKey, DateTime startAt,
        List<JourneyEntity> journeyEntities, Direction dir);
}