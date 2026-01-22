using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Train;

public interface IUpdateCurrentTrainTrackUseCase
{
    Task<bool> ExecuteAsync(TrainEntity trainEntity, TrackEntity trackEntity);
}