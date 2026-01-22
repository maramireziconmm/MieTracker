using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.QueryService;

public interface ITrayectoRecorridoQueryService
{
    Task<List<JourneyRouteEntity>> GetAllAsync();
}