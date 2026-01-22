using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Domain.QueryService;

public interface IControlPointQueryService
{
    Task<List<ControlPointEntity>> GetAllAsync();
    Task<ControlPointEntity?> GetByExternalIdAsync(int externalId);
    Task<ControlPointEntity?> GetByNemonicIdAsync(string nemonic);
    Task<ControlPointEntity?> GetByMieNemonicAsync(string mieNemoniC);
}