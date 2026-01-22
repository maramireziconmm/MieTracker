namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Dto;

/// <summary>
///     Dto que representa la tabla 'servicios' de TransIT
/// </summary>
public class ServiciosDto
{
    public int Id { get; set; }
    public int IdTrayecto { get; set; }
    public int IdSentido { get; set; }
    public string ClaveTecnica { get; set; } = string.Empty;
    public string ClaveMie { get; set; } = string.Empty;
    public int ControlType { get; set; }
    public DateTime InicioServicio { get; set; }
    public DateTime InicioTecnico { get; set; }
    public DateTime FinServicio { get; set; }
    public int IdSistemasExternosElemento { get; set; }
}