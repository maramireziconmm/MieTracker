using Dapper;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Dto;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Mappers;
using Microsoft.Extensions.Configuration;

namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService.PuntoControl;

public class PuntoControlQueryService : BaseQueryService, IPuntoControlQueryService
{
    public PuntoControlQueryService(IConfiguration configuration) : base(configuration)
    {
    }

    public async Task<List<ControlPointEntity>> GetAllAsync()
    {
        const string sql = """
                           SELECT 
                               idPuntos_control AS Id, 
                               Denominacion, 
                               NemonicoMie AS `MieNemonic`,
                               Nemonico AS `Nemonic`
                           FROM puntos_control
                           """;

        var query = await Connection.QueryAsync<PuntosControlDto>(sql);
        return query.Select(x => x.ToDomain()).ToList();
    }
}