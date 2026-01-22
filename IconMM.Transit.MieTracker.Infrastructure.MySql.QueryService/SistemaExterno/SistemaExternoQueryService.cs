using Dapper;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Dto;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Mappers;
using Microsoft.Extensions.Configuration;

namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService.SistemaExterno;

public class SistemaExternoQueryService : BaseQueryService, ISistemaExternoQueryService
{
    public SistemaExternoQueryService(IConfiguration configuration) : base(configuration)
    {
    }

    public async Task<List<MieEntity>> GetAllAsync()
    {
        const string sql = """
                           SELECT
                           se.Denominacion AS `SistemaExternoDenominacion`,
                           se.idsistemas_externos AS `SistemaExternoId`,
                           sec.Denominacion AS `SistemaExternoConectorDenominacion`,
                           sep.Denominacion AS Protocol,
                           s.Denominacion AS Setting,
                           secp.Value AS `Valor`,
                           s.DefaultValue AS `ValorPorDefecto`,
                           s.AllowNull AS `PermiteNulo`,
                           sec.Enabled AS `IsActive`
                           FROM sistemas_externos se
                           LEFT JOIN sistemas_externos_protocolo sep ON (sep.idsistemas_externos_protocolo = se.idsistemas_externos_protocolo)
                           INNER JOIN sistemas_externos_conector sec ON (se.idsistemas_externos = sec.idsistemas_externos)
                           LEFT JOIN sistemas_externos_conector_parametros secp ON (secp.idSistemas_externos_conector = sec.idSistemas_externos_conector)
                           LEFT JOIN settings s ON (s.idSettings = secp.idSettings)
                           """;

        var query = (await Connection.QueryAsync<SistemaExternoConfiguracionDto>(sql)).ToList();

        // Agrupamos por la demoninación del sistema externo conector y luego transformamos a dominio
        return query
            .GroupBy(x => x.SistemaExternoConectorDenominacion)
            .Select(x => x.ToList().ToDomain())
            .ToList();
    }
}