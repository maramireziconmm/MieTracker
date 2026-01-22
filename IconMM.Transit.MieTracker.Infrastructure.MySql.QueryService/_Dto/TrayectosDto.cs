namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Dto;

/// <summary>
///     Dto que representa la tabla 'trayectos' de TransIt
/// </summary>
public class TrayectosDto
{
    public int Id { get; set; }
    public int TrayectoTipoId { get; set; }
    public string Denominacion { get; set; } = string.Empty;
    public string CodigoPublico { get; set; } = string.Empty;
    public string NemonicoVa { get; set; } = string.Empty;
    public string IdentificadorLinea { get; set; } = string.Empty;
    public string NemonicoLinea { get; set; } = string.Empty;
}