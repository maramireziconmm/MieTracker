using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.QueryService;

public interface ITrainRouteQueryService
{
    Task<List<TrainRouteEntity>> GetAllAsync();
    IAsyncEnumerable<TrainRouteEntity> GetAllStreamAsync(int batchSize = 10_000);
    Task<List<TrainRouteEntity>?> GetByExternalTrainId(int externalTrainId);

    Task<List<TrainRouteEntity>?> GetByTechnicalKeyAsync(string technicalKey);

    Task<TrainRouteEntity?> GetByExternalTrainIdTechnicalKeyExtControlPointIdAsync(int externalTrainId,
        string technicalKey, int externalControlPointId);

    Task<TrainRouteEntity?> GetByControlPointNemonicAndTrainIdAsync(string controlPointNemonic, int trainId);
    Task<List<TrainRouteEntity>> GetByControlPointNemonicAndTrainIdListAsync(string controlPointNemonic, int trainId);
}