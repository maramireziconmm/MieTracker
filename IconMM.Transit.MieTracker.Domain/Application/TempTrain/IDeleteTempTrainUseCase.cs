using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.TempTrain;

public interface IDeleteTempTrainUseCase
{
    Task ExecuteAsync(TempTrainEntity tempTrainEntity);
}