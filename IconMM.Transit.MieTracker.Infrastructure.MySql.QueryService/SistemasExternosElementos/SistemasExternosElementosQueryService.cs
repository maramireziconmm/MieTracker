using Dapper;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Dto;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Mappers;
using Microsoft.Extensions.Configuration;

namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService.SistemasExternosElementos;

public class SistemasExternosElementosQueryService : BaseQueryService, ISistemasExternosElementosQueryService
{
    public SistemasExternosElementosQueryService(IConfiguration configuration) : base(configuration)
    {
    }

    public async Task<List<TrackEntity>> GetAllAsync()
    {
        const string sql = """
                           SELECT
                               SEE.idsistemas_externos_elementos AS `Id`,
                               SEE.idsistemas_externos_elementos_tipos AS `IdSistemasExternosElementosTipos`,
                               SEE.idsistemas_externos AS `IdSistemasExternos`,
                               SEE.Denominacion,
                               SEE.Enabled, 
                               SEE.SentidoEntradaPc - 1 AS `SentidoEntradaPc`,
                               PC.idPuntos_control AS `IdPuntoControl`,
                               v.Orden AS `TrackPosition`
                           FROM sistemas_externos_elementos SEE
                           INNER JOIN puntos_control PC ON PC.idPuntos_control = SEE.idPuntos_control
                           LEFT JOIN vias v ON v.idsistemas_externos_elementos = SEE.idsistemas_externos_elementos
                           """;

        var query = await Connection.QueryAsync<SistemasExternosElementosDto>(sql);
        return query.Select(x => x.ToDomain()).ToList();
    }
}