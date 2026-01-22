using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Dto;

namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Mappers;

public static class TrayectosRecorridoMapper
{
    public static JourneyRouteEntity ToDomain(this TrayectosRecorridoDto dto)
    {
        return new JourneyRouteEntity
        {
            ExternalId = dto.Id,
            ExternalJourneyId = dto.IdTrayecto,
            ExternalControlPointId = dto.IdPuntoControl,
            TourType = (JourneyTourType)dto.IdTipoRecorrido,
            Direction = dto.IdSentido switch
            {
                1 => Direction.Right,
                2 => Direction.Left,
                _ => Direction.Unknown
            },
            Order = dto.Orden,
            TimeStopped = dto.TiempoParada,
            TimeNextStop = dto.TiempoSiguienteParada,
            RegulationOffset = dto.RegulationOffset
        };
    }
}