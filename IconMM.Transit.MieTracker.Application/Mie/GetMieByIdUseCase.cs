using IconMM.Transit.MieTracker.Domain.Application.HybridCache;
using IconMM.Transit.MieTracker.Domain.Application.Mie;
using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Application.Mie;

public class GetMieByIdUseCase : IGetMieByIdUseCase
{
    private readonly IGetAllMiesFromMieTrackingUseCase _getAllMiesFromMieTrackingUseCase;
    private readonly IGetCachedValueByKeyUseCase _getCachedValueByKeyUseCase;

    public GetMieByIdUseCase(IGetAllMiesFromMieTrackingUseCase getAllMiesFromMieTrackingUseCase,
        IGetCachedValueByKeyUseCase getCachedValueByKeyUseCase)
    {
        _getAllMiesFromMieTrackingUseCase = getAllMiesFromMieTrackingUseCase;
        _getCachedValueByKeyUseCase = getCachedValueByKeyUseCase;
    }

    public async Task<MieEntity?> ExecuteAsync(string id)
    {
        return (await _getCachedValueByKeyUseCase.ExecuteAsync(
                    "all_mies",
                    ["mie"],
                    async () => await _getAllMiesFromMieTrackingUseCase.ExecuteAsync(),
                    CancellationToken.None
                )
            )
            .Find(x => x.Id == id);
    }
}