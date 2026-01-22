using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.QueryService;

public interface ITempTrainQueryService
{
    Task<TempTrainEntity?> GetByTrainLineAndDirectionAsync(string technicalKey, Direction direction,
        int journeyExternalId);

    Task<TempTrainEntity?> GetByTechnicalKeyAndControlPointMieNemonicAsync(string technicalKey,
        string controlPointMieNemonic);
}