using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Train;

public interface ICheckTrainGarageLockInUseCase
{
    Task<GarageLockInEntity?> ExecuteAsync(TrainEntity train);
}