using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Train;

public interface IPurgeTrainUseCase
{
    Task ExecuteAsync(TempTrainEntity temptrain, TrainEntity train);
}