namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Dto;

/// <summary>
///     Dto que representa la tabla 'sistemas_externos_elementos' de TransIt
/// </summary>
public class SistemasExternosElementosDto
{
    public int Id { get; set; }
    public int IdSistemasExternosElementosTipos { get; set; }
    public int IdSistemasExternos { get; set; }
    public string Denominacion { get; set; } = string.Empty;
    public bool Enabled { get; set; }
    public int SentidoEntradaPc { get; set; }
    public int IdPuntoControl { get; set; }
    public int TrackPosition { get; set; }
}