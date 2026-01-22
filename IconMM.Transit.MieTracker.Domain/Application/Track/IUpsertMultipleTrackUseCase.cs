using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Track;

public interface IUpsertMultipleTrackUseCase
{
    Task<List<TrackEntity>> ExecuteAsync(List<TrackEntity> entities);
}