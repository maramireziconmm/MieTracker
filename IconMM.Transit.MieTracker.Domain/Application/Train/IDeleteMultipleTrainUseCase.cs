using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Train;

public interface IDeleteMultipleTrainUseCase
{
    Task<bool> ExecuteAsync(List<TrainEntity> entities);
}