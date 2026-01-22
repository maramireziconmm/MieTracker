using Dapper;
using IconMM.Transit.MieTracker.Domain.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Dto;
using Microsoft.Extensions.Configuration;

namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService.SistemasExternosPuntosControlNemonicos;

public class SistemasExternosPuntosControlNemonicosQueryService : BaseQueryService,
    ISistemasExternosPuntosControlNemonicosQueryService
{
    public SistemasExternosPuntosControlNemonicosQueryService(IConfiguration configuration) : base(configuration)
    {
    }

    public async IAsyncEnumerable<(int ControlPointId, string[] Nemonics)> GetAllStreamAsync(int batchSize = 50_000)
    {
        const string sql = """
                            SELECT 
                                idsistemas_externos_puntos_control_nemonicos AS Id,
                                idPunto_control AS IdPuntoControl,
                                Nemonico
                           FROM sistemas_externos_puntos_control_nemonicos
                           WHERE 
                               idsistemas_externos_puntos_control_nemonicos > @lastId
                           ORDER BY 
                               idsistemas_externos_puntos_control_nemonicos
                           LIMIT @batchSize
                           """;
        long lastId = 0;

        while (true)
        {
            var rows = (await Connection
                    .QueryAsync<SistemasExternosPuntosControlNemonicosDto>(sql,
                        new { lastId, batchSize }))
                .ToList();

            if (rows.Count == 0) break;

            // Agrupar por IdPuntoControl dentro del batch
            var grouped = rows
                .GroupBy(r => r.IdPuntoControl)
                .Select(g => (
                    IdPuntoControl: g.Key,
                    Nemonicos: g.Select(x => x.Nemonico).ToArray()
                ));

            foreach (var group in grouped) yield return group;

            lastId = rows[^1].Id;
        }
    }
}