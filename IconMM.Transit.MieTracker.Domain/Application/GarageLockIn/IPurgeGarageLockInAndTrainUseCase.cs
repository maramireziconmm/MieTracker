using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.GarageLockIn;

public interface IPurgeGarageLockInAndTrainUseCase
{
    Task ExecuteAsync(GarageLockInEntity garageLockIn, TrainEntity train, string trackDenomination);
}