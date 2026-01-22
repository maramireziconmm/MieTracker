using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.QueryService;

public interface IGarageLockInQueryService
{
    Task<GarageLockInEntity?> GetGarageLockInByTecnicalKeyDirectionGarageLockInDenoAsync(string tecnicalKey,
        Direction direction);
}