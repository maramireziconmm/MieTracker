using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Train;

public interface IUpsertMultipleTrainUseCase
{
    Task<List<TrainEntity>> ExecuteAsync(List<TrainEntity> entities);
}