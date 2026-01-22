using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.QueryService;

public interface ITrainQueryService
{
    Task<List<TrainEntity>> GetAllAsync();

    Task<TrainEntity?> GetByTechnicalKeyDirAndExternalJourneyIdAsync(string technicalKey,
        Direction direction, int externalJourneyId);

    Task<TrainEntity?> GetByTechnicalKeyAsync(string technicalKey);
    Task<TrainEntity?> GetByTechnicalKeyAndDirAsync(string technicalKey, Direction direction);
}