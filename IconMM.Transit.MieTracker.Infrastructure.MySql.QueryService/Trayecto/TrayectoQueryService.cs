using Dapper;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Dto;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Mappers;
using Microsoft.Extensions.Configuration;

namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService.Trayecto;

public class TrayectoQueryService : BaseQueryService, ITrayectoQueryService
{
    public TrayectoQueryService(IConfiguration configuration) : base(configuration)
    {
    }

    public async Task<List<JourneyEntity>> GetAllAsync()
    {
        const string sql = """
                           SELECT 
                             t.idTrayectos AS Id,
                             t.idTrayecto_tipo AS TrayectoTipoId,
                             t.Denominacion AS Denominacion,
                             NULLIF(TRIM(SUBSTRING_INDEX(t.CodigoPublico, ';', 1)), '') AS NemonicoVa,
                             NULLIF(TRIM(SUBSTRING_INDEX(t.CodigoPublico, ';', -1)), '') AS CodigoPublico,
                             l.Identificador AS `IdentificadorLinea`
                           FROM trayectos t
                           INNER JOIN lineas l ON l.idLineas = t.idLinea
                           """;

        var query = await Connection.QueryAsync<TrayectosDto>(sql);
        return query.Select(x => x.ToDomain()).ToList();
    }
}