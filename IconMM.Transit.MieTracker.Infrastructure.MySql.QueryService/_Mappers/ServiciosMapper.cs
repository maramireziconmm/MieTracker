using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Domain.Utils;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Dto;

namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Mappers;

public static class ServiciosMapper
{
    public static TrainEntity ToDomain(this ServiciosDto dto)
    {
        return new TrainEntity
        {
            ExternalId = dto.Id,
            ExternalJourneyId = dto.IdTrayecto,
            Direction = dto.IdSentido == 1 ? Direction.Right : Direction.Left,
            TechnicalKey = dto.ClaveTecnica,
            MieKey = dto.ClaveMie,
            StartAt = dto.InicioServicio.ToLocalSafe(),
            TechnicalStartAt = dto.InicioTecnico.ToLocalSafe(),
            EndAt = dto.FinServicio.ToLocalSafe(),
            ExternalCurrentTrackId = dto.IdSistemasExternosElemento,
            ControlType = (TrainControlType)dto.ControlType
        };
    }
}