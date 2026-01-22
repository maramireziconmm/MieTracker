using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.QueryService;

public interface IServiciosQueryService
{
    Task<List<TrainEntity>> GetAllAsync(int batchSize = 50_000);
}