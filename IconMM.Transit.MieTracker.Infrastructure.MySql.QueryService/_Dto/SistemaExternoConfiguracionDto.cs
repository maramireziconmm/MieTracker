namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Dto;

/// <summary>
///     Dto que representa la tabla 'sistemas_externos -> protocolo -> connector -> parametros' de TransIt
/// </summary>
public class SistemaExternoConfiguracionDto
{
    public int SistemaExternoId { get; set; }
    public string SistemaExternoDenominacion { get; set; } = string.Empty;
    public string SistemaExternoConectorDenominacion { get; set; } = string.Empty;
    public string Protocolo { get; set; } = string.Empty;
    public string Setting { get; set; } = string.Empty;
    public string Valor { get; set; } = string.Empty;
    public string ValorPorDefecto { get; set; } = string.Empty;
    public bool PermiteNulo { get; set; }
    public bool IsActive { get; set; }
}