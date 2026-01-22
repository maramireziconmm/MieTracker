using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Repository;

public interface ITrackRepository
{
    Task<List<TrackEntity>> CreateMultiple(List<TrackEntity> entities);
    Task<List<TrackEntity>> UpsertMultiple(List<TrackEntity> entities);
    Task<bool> DeleteMultiple(List<TrackEntity> entities);
}