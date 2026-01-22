using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Application.Train;

public interface IUpdateTrainTechnicalKeyUseCase
{
    Task<TrainEntity?> ExecuteAsync(string oldTechnicalKey, string newTechnicalKey, Direction direction,
        string lineNemonic);
}