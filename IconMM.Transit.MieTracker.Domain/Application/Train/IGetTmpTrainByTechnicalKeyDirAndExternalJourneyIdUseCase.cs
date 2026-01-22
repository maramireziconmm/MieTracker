using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Application.Train;

public interface IGetTmpTrainByTechnicalKeyDirAndExternalJourneyIdUseCase
{
    Task<TempTrainEntity?> ExecuteAsync(string technicalKey, Direction direction, int journeyExternalId);
}