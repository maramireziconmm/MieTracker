using IconMM.Transit.MieTracker.Domain.Application.GarageLockIn;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.QueryService;

namespace IconMM.Transit.MieTracker.Application.GarageLockIn;

public class GetGarageLockInByTecnicalKeyDirUseCase : IGetGarageLockInByTecnicalKeyDirUseCase
{
    private readonly IGarageLockInQueryService _garageLockInQueryService;

    public GetGarageLockInByTecnicalKeyDirUseCase(IGarageLockInQueryService garageLockInQueryService)
    {
        _garageLockInQueryService = garageLockInQueryService;
    }

    public async Task<GarageLockInEntity?> ExecuteAsync(string tecnicalKey, Direction direction)
    {
        var garageLockIn =
            await _garageLockInQueryService.GetGarageLockInByTecnicalKeyDirectionGarageLockInDenoAsync(tecnicalKey,
                direction);
        return garageLockIn;
    }
}