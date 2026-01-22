using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.QueryService;

public interface ITrackQueryService
{
    Task<List<TrackEntity>> GetAllAsync();

    public Task<TrackEntity?> GetByDenominationAsync(string denomination);
    Task<TrackEntity?> GetByDenominationAndDirectionAsync(string denomination, Direction direction);
}