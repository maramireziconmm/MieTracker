using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Dto;

namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Mappers;

public static class TrayectosMapper
{
    public static JourneyEntity ToDomain(this TrayectosDto dto)
    {
        return new JourneyEntity
        {
            Id = "",
            ExternalId = dto.Id,
            JourneyTypeId = (JourneyType)dto.TrayectoTipoId,
            Denomination = dto.Denominacion,
            CurrentVa = dto.CodigoPublico,
            LineNemonic = dto.IdentificadorLinea,
            VaNemonic = dto.NemonicoVa
        };
    }
}