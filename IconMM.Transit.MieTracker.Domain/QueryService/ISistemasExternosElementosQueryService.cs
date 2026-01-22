using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.QueryService;

public interface ISistemasExternosElementosQueryService
{
    Task<List<TrackEntity>> GetAllAsync();
}