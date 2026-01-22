using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Track;

public interface IDeleteMultipleTrackUseCase
{
    Task<bool> ExecuteAsync(List<TrackEntity> entities);
}