using IconMM.Transit.MieTracker.Domain.Application.HybridCache;
using IconMM.Transit.MieTracker.Domain.Application.Mie;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.Mie;

public class GetMiesWithThirdPartyPublicationUseCase : IGetMiesWithThirdPartyPublicationUseCase
{
    private readonly IGetCachedValueByKeyUseCase _getCachedValue;
    private readonly ILogger<GetMiesWithThirdPartyPublicationUseCase> _logger;
    private readonly IMieQueryService _queryService;

    public GetMiesWithThirdPartyPublicationUseCase(IMieQueryService mieQueryService,
        ILogger<GetMiesWithThirdPartyPublicationUseCase> logger,
        IGetCachedValueByKeyUseCase getCachedValue)
    {
        _queryService = mieQueryService;
        _logger = logger;
        _getCachedValue = getCachedValue;
    }

    public async Task<List<MieEntity>> ExecuteAsync()
    {
        _logger.LogDebug("[{className}] Starting retrieval of MIEs...", GetType().Name);

        var mies = await _getCachedValue.ExecuteAsync(
            "ThirdPartyPublication",
            ["mies_with_tpp"],
            async () => await _queryService.GetMiesWithThirdPartyPublicationAsync(),
            CancellationToken.None
        );

        _logger.LogDebug("[{className}] Retrieved {count} MIE entities successfully.", GetType().Name, mies.Count);
        return mies;
    }
}