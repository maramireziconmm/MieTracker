using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Dto;

namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Mappers;

public static class PuntosControlMapper
{
    public static ControlPointEntity ToDomain(this PuntosControlDto dto)
    {
        return new ControlPointEntity
        {
            ExternalId = dto.Id,
            Denomination = dto.Denominacion,
            Nemonic = dto.Nemonic,
            MieNemonic = dto.MieNemonic
        };
    }
}