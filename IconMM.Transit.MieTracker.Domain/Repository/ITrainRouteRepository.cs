using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Repository;

public interface ITrainRouteRepository
{
    Task<List<TrainRouteEntity>> CreateMultiple(List<TrainRouteEntity> entities);
    Task<List<TrainRouteEntity>> UpsertMultiple(List<TrainRouteEntity> entities);
    Task<bool> DeleteMultiple(List<TrainRouteEntity> entities);
}