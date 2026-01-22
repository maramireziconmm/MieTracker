using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Track;

public interface IGetAllTracksFromMieTrackingUseCase
{
    Task<List<TrackEntity>> ExecuteAsync();
}