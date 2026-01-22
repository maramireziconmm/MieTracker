using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Repository;

public interface ITempTrainRepository
{
    Task<TempTrainEntity?> AddAsync(TempTrainEntity entity);

    // Task UpdateAsync(TempTrainEntity entity);
    Task DeleteAsync(TempTrainEntity entity);
}