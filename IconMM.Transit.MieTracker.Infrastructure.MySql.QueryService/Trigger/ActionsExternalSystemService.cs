using Dapper;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;
using Microsoft.Extensions.Configuration;

namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService.Trigger;

public class ActionsExternalSystemService : BaseQueryService, IActionsExternalSystemService
{
    public ActionsExternalSystemService(IConfiguration configuration) : base(configuration)
    {
    }

    /// <summary>
    ///     Gets all triggers from the external system actions.
    /// </summary>
    /// <returns></returns>
    public async Task<List<TriggerEntity>> GetAllTriggersAsync()
    {
        const string sql = """
                           SELECT
                           	tvSeAc.SE_ID `ExternalSystemId`,
                           	tvSeAc.SEE_Deno AS `TrackDeno`,
                           	tvSeAc.SETE_Id AS `ExternalSystemEventType`,
                           	tvSeAc.SEAS_SentidoExternalID AS `Direction`,
                           	pc.Denominacion AS `ServerDeno`,
                           	pc.NemonicoMIE AS `ServerNemonic`,
                           	tvSeAc.SEE_PC AS `ControlPointIdDestination`,
                           	pc2.Nemonico AS `ControlPointNemonicDestination`,
                           	ge.Nemonico `EventToGenerateNemonic`
                           FROM
                           	tv_se_acciones tvSeAc
                           	INNER JOIN servidores s ON s.idservidores = tvSeAc.SEA_Servidor
                           	INNER JOIN puntos_control pc ON pc.idPuntos_control = s.idPunto_control
                           	INNER JOIN puntos_control pc2 ON pc2.idPuntos_control = tvSeAc.SEE_PC
                           	INNER JOIN grupos_eventos ge ON ge.idGrupos_eventos = tvSeAc.GE_ID
                           	INNER JOIN tipos_evento te ON te.idTipos_eventos = ge.idTipos_evento
                           GROUP BY `TrackDeno`, `EventToGenerateNemonic`, `Direction`
                           """;


        var result = (await Connection.QueryAsync<TriggerEntity>(sql)).ToList();
        return result;
    }
}