using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Application.TempTrain;

public interface IGetIfGotTmpTrainUseCase
{
    Task<TempTrainEntity?> ExecuteAsync(string technicalKey, Direction direction, int journeyExternalId);
}