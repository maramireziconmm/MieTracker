using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Train;

public interface ICheckIfTrainIsInTheLastControlPointUseCase
{
    Task<bool> ExecuteAsync(TrackEntity track, string lineNemonic);
}