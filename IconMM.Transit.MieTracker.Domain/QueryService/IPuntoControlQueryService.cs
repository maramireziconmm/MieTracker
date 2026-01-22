using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.QueryService;

public interface IPuntoControlQueryService
{
    Task<List<ControlPointEntity>> GetAllAsync();
}