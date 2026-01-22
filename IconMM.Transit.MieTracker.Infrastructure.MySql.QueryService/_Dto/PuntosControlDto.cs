namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Dto;

/// <summary>
///     Dto que representa la tabla 'puntos_control' de TransIt
/// </summary>
public class PuntosControlDto
{
    public int Id { get; set; }
    public string Denominacion { get; set; } = string.Empty;
    public string Nemonic { get; set; } = string.Empty;
    public string MieNemonic { get; set; } = string.Empty;
}