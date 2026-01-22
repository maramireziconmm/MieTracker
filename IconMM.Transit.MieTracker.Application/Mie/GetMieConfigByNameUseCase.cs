using IconMM.Transit.MieTracker.Domain.Application.Mie;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;
using IconMM.Transit.MieTracker.Domain.Repository;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace IconMM.Transit.MieTracker.Application.Mie;

public class GetMieConfigByNameUseCase : IGetMieConfigByNameUseCase
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<GetMieConfigByNameUseCase> _logger;
    private readonly IMieQueryService _queryService;
    private readonly IMieRepository _repository;

    public GetMieConfigByNameUseCase(
        IMieQueryService queryService,
        IMieRepository mieRepository,
        IConfiguration configuration,
        ILogger<GetMieConfigByNameUseCase> logger)
    {
        _queryService = queryService;
        _configuration = configuration;
        _logger = logger;
        _repository = mieRepository;
    }

    public async Task<MieEntity?> Execute(string mieName)
    {
        // Buscamos la MIE en Mongo
        var mie = await _queryService.GetMieConfigByNameAsync(mieName);

        // Patrón Guard
        // Básicamente retornar la acción más corta antes
        if (mie != null) return mie;

        _logger.LogWarning("No se encontró la MIE '{MieName}' en Mongo. Buscando en configuración local...", mieName);

        var section = _configuration.GetSection("MiesFallback");
        mie = section.Get<MieEntity>();

        if (!section.Exists() || mie == null)
        {
            // Si no hay MIE en appsettings.json retornar null
            _logger.LogError("No se encontró la MIE '{MieName}' en configuración local.", mieName);
            return null;
        }

        // Si se encuentra, la creamos en Mongo
        _logger.LogInformation("MIE '{MieName}' cargada desde appsettings.json.", mieName);
        await _repository.CreateMieEntityAsync(mie);
        return mie;
    }
}