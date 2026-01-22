using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Application.Train;

public interface IGetTrainByTechnicalKeyDirAndExternalJourneyIdUseCase
{
    Task<TrainEntity?> ExecuteAsync(string technicalKey, Direction direction, int journeyExternalId);
}