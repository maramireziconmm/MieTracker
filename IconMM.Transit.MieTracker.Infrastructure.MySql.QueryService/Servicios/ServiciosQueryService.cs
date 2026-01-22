using Dapper;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Dto;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Mappers;
using Microsoft.Extensions.Configuration;

namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService.Servicios;

public class ServiciosQueryService : BaseQueryService, IServiciosQueryService
{
    public ServiciosQueryService(IConfiguration configuration) : base(configuration)
    {
    }

    public async Task<List<TrainEntity>> GetAllAsync(int batchSize = 50_000)
    {
        const string sql = """
                           SELECT
                           	s.idServicios AS `Id`,
                           	s.idTrayecto AS `IdTrayecto`,
                           	s.idSentido AS `IdSentido`,
                           	s.IdTipos_Control AS `ControlType`,
                           	s.ClaveTecnica,
                           	s.ClaveMIE AS `ClaveMie`,
                           	s.Inicio_servicio AS `InicioServicio`,
                           	s.Inicio_tecnico AS `InicioTecnico`,
                           	s.Fin_servicio AS `FinServicio`,
                           	s.idsistemas_externos_elemento AS `IdSistemaExternoElemento`
                           FROM
                           	servicios s
                           WHERE s.idServicios > @LastId
                           ORDER BY s.idServicios
                           LIMIT @BatchSize
                           """;

        long lastId = 0;
        var allEntities = new List<TrainEntity>();

        while (true)
        {
            var rows = (await Connection
                    .QueryAsync<ServiciosDto>(sql, new { LastId = lastId, BatchSize = batchSize }))
                .ToList();

            if (rows.Count == 0) break;
            allEntities.AddRange(rows.Select(x => x.ToDomain()));

            lastId = allEntities[^1].ExternalId;
        }

        return allEntities;
    }
}