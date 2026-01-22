using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Dto;

namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Mappers;

public static class SistemaExternoConfiguracionMapper
{
    public static MieEntity ToDomain(this List<SistemaExternoConfiguracionDto> dtos)
    {
        var settings = dtos
            .Where(x =>
                !string.IsNullOrWhiteSpace(x.Setting) &&
                !string.IsNullOrWhiteSpace(x.SistemaExternoConectorDenominacion) &&
                (!string.IsNullOrWhiteSpace(x.Valor) || !string.IsNullOrWhiteSpace(x.ValorPorDefecto)) &&
                (Enum.TryParse<Setting>(x.Setting, true, out var parsed)
                    ? parsed
                    : Setting.Unknown) != Setting.Unknown
            )
            .GroupBy(x =>
                Enum.TryParse<Setting>(x.Setting, true, out var parsed)
                    ? parsed
                    : Setting.Unknown) // elimina claves duplicadas
            .ToDictionary(
                g => g.Key,
                g => string.IsNullOrEmpty(g.First().Valor)
                    ? g.First().ValorPorDefecto
                    : g.First().Valor
            );

        return new MieEntity
        {
            ExternalControlSystem = dtos[0].SistemaExternoId,
            Settings = settings,
            Denomination = dtos[0].SistemaExternoConectorDenominacion,
            IsActive = dtos[0].IsActive
        };
    }
}