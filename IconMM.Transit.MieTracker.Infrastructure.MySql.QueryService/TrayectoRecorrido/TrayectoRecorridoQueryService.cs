using Dapper;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Dto;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Mappers;
using Microsoft.Extensions.Configuration;

namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService.TrayectoRecorrido;

public class TrayectoRecorridoQueryService : BaseQueryService, ITrayectoRecorridoQueryService
{
    public TrayectoRecorridoQueryService(IConfiguration configuration) : base(configuration)
    {
    }

    public async Task<List<JourneyRouteEntity>> GetAllAsync()
    {
        const string sql = """
                           SELECT
                           	tr.idTrayectos_recorrido AS `Id`,
                           	tr.idTrayecto AS `IdTrayecto`,
                           	tr.idPunto_Control AS `IdPuntoControl`,
                           	tr.idSentido AS `IdSentido`,
                           	tr.Orden AS `Orden`,
                           	tr.TiempoParada,
                           	tr.TiempoSiguienteParada,
                           	tr.idTipo_recorrido AS `IdTipoRecorrido`,
                           	tvSeAc.SEA_OffsetRegulacion AS `RegulationOffset`
                           FROM
                           	trayectos_recorrido tr
                           	INNER JOIN tv_se_acciones tvSeAc ON tr.idPunto_Control = tvSeAc.SEE_PC
                           	GROUP BY tr.idTrayectos_recorrido
                           	ORDER BY tr.Orden
                           """;

        var query = await Connection.QueryAsync<TrayectosRecorridoDto>(sql);
        return query.Select(x => x.ToDomain()).ToList();
    }
}