using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.QueryService;

public interface ISistemaExternoQueryService
{
    Task<List<MieEntity>> GetAllAsync();
}