using Dapper;
using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.QueryService;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Dto;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Mappers;
using Microsoft.Extensions.Configuration;

namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService.ServiciosRecorrido;

public class ServiciosRecorridoQueryService : BaseQueryService, IServiciosRecorridoQueryService
{
    public ServiciosRecorridoQueryService(IConfiguration configuration) : base(configuration)
    {
    }

    public async Task<List<TrainRouteEntity>> GetAllAsync(int batchSize = 50_000)
    {
        const string sql = """
                              SELECT
                                  idServicios_recorrido AS `Id`,
                                  idServicio AS `IdServicio`,
                                  idPunto_Control AS `IdPuntoControl`,
                                  idTipo_recorrido AS `IdTipoRecorrido`,
                                  idTipo_recorrido AS `TrainRouteType`,
                                  Orden,
                                  ClaveTecnica,
                                  HoraLlegadaTeorica,
                                  HoraLlegadaVigente,
                                  HoraSalidaTeorica,
                                  HoraSalidaVigente,
                                  TiempoParada,
                                  TiempoSiguienteParada,
                                  ViaLlegadaTeorica,
                                  ViaLlegadaVigente,
                                  ViaSalidaTeorica,
                                  ViaSalidaVigente,
                                  Entrado,
                                  Salido
                              FROM servicios_recorrido
                              WHERE idServicios_recorrido > @LastId
                              ORDER BY idServicios_recorrido
                              LIMIT @BatchSize
                           """;

        long lastId = 0;
        var allEntities = new List<TrainRouteEntity>();

        while (true)
        {
            var rows = (await Connection
                    .QueryAsync<ServiciosRecorridoDto>(sql, new { LastId = lastId, BatchSize = batchSize }))
                .ToList();

            if (rows.Count == 0) break;
            allEntities.AddRange(rows.Select(x => x.ToDomain()));

            lastId = allEntities[^1].ExternalId;
        }

        return allEntities;
    }

    public async IAsyncEnumerable<TrainRouteEntity> GetAllStreamAsync(int batchSize = 50_000)
    {
        const string sql = """
                              SELECT
                                  idServicios_recorrido AS `Id`,
                                  idServicio AS `IdServicio`,
                                  idPunto_Control AS `IdPuntoControl`,
                                  idTipo_recorrido AS `IdTipoRecorrido`,
                                  IdTipos_Control AS `ControlType`,
                                  idTipo_recorrido AS `TrainRouteType`,
                                  Orden,
                                  ClaveTecnica,
                                  HoraLlegadaTeorica,
                                  HoraLlegadaVigente,
                                  HoraSalidaTeorica,
                                  HoraSalidaVigente,
                                  TiempoParada,
                                  TiempoSiguienteParada,
                                  ViaLlegadaTeorica,
                                  ViaLlegadaVigente,
                                  ViaSalidaTeorica,
                                  ViaSalidaVigente,
                                  Entrado,
                                  Salido
                              FROM servicios_recorrido
                              WHERE idServicios_recorrido > @LastId
                              ORDER BY idServicios_recorrido
                              LIMIT @BatchSize
                           """;

        long lastId = 0;

        while (true)
        {
            var rows = (await Connection
                    .QueryAsync<ServiciosRecorridoDto>(sql, new { LastId = lastId, BatchSize = batchSize }))
                .ToList();

            if (rows.Count == 0) break;

            foreach (var row in rows) 
                yield return row.ToDomain();

            lastId = rows[^1].Id;
        }
    }
}