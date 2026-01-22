using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.QueryService;

public interface IServiciosRecorridoQueryService
{
    Task<List<TrainRouteEntity>> GetAllAsync(int batchSize = 50_000);
    IAsyncEnumerable<TrainRouteEntity> GetAllStreamAsync(int batchSize = 50_000);
}