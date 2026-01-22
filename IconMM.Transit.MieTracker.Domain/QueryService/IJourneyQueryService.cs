using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.QueryService;

public interface IJourneyQueryService
{
    Task<List<JourneyEntity>> GetAllAsync();

    Task<JourneyEntity> GetByExternalSystemIdAsync(int externalId);
    Task<List<JourneyEntity>?> GetByLineNemonicAdnJourneyTypeAsync(string lineNemonic);
}