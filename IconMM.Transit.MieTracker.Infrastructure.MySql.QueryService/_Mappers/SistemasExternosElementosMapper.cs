using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Dto;

namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Mappers;

public static class SistemasExternosElementosMapper
{
    public static TrackEntity ToDomain(this SistemasExternosElementosDto dto)
    {
        return new TrackEntity
        {
            ExternalId = dto.Id,
            Denomination = dto.Denominacion,
            ExternalSystemId = dto.IdSistemasExternos,
            IsEnabled = dto.Enabled,
            TrackType = (TrackType)dto.IdSistemasExternosElementosTipos,
            Direction = (Direction)dto.SentidoEntradaPc,
            ExternalControlPointId = dto.IdPuntoControl,
            TrackPosition = dto.TrackPosition
        };
    }
}