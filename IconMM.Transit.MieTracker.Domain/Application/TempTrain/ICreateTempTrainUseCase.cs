using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Application.TempTrain;

public interface ICreateTempTrainUseCase
{
    Task<TempTrainEntity?> ExecuteAsync(Direction originalDirection,
        Direction tempDirection,
        string technicalKey,
        int externaljourneyId);
}