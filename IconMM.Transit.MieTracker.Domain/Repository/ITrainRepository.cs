using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Repository;

public interface ITrainRepository
{
    Task<List<TrainEntity>> CreateMultiple(List<TrainEntity> entities);
    Task<List<TrainEntity>> UpsertMultiple(List<TrainEntity> entities);
    Task<TrainEntity?> UpdateOneAsync(TrainEntity entity);
    Task<bool> DeleteMultiple(List<TrainEntity> entities);
}