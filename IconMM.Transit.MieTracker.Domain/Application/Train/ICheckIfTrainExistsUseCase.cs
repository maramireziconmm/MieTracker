using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Application.Train;

public interface ICheckIfTrainExistsUseCase
{
    Task<TrainEntity?> ExecuteAsync(string line, Direction direction, string trainName);
}