using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.Application.Track;

public interface IGetAllTracksFromTransitUseCase
{
    Task<List<TrackEntity>> ExecuteAsync();
}