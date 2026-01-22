using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.QueryService;

public interface ITrayectoQueryService
{
    Task<List<JourneyEntity>> GetAllAsync();
}