using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.Utils;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Dto;

namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Mappers;

public static class ServiciosRecorridoMapper
{
    public static TrainRouteEntity ToDomain(this ServiciosRecorridoDto dto)
    {
        return new TrainRouteEntity
        {
            ExternalId = dto.Id,
            ExternalTrainId = dto.IdServicio,
            ExternalControlPointId = dto.IdPuntoControl,
            ExternalRouteTypeId = dto.IdTipoRecorrido,
            Order = dto.Orden,
            TechnicalKey = dto.ClaveTecnica,
            TheoreticalArrival = dto.HoraLlegadaTeorica.ToLocalSafe(),
            CurrentArrival = dto.HoraLlegadaVigente.ToLocalSafe(),
            TheoreticalDeparture = dto.HoraSalidaTeorica.ToLocalSafe(),
            CurrentDeparture = dto.HoraSalidaVigente.ToLocalSafe(),
            TimeNextStop = dto.TiempoSiguienteParada,
            TimeStopped = dto.TiempoParada,
            ExternalTheoreticalArrivalTrackId = dto.ViaLlegadaTeorica,
            ExternalCurrentArrivalTrackId = dto.ViaLlegadaVigente,
            ExternalTheoreticalDepartureTrackId = dto.ViaSalidaTeorica,
            ExternalCurrentDepartureTrackId = dto.ViaSalidaVigente,
            HasEntered = dto.Entrado,
            HasExited = dto.Salido,
            ControlType = (TrainControlType)dto.ControlType,
            TrainRouteType = (TrainRouteType)dto.TrainRouteType
        };
    }
}