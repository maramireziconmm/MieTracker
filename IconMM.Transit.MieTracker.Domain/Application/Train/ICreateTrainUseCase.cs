using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Application.Train;

public interface ICreateTrainUseCase
{
    Task<TrainEntity?> ExecuteAsync(string technicalKey, DateTime startupService, Direction direction,
        int externalJourneyId);
}