namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Dto;

/// <summary>
///     Dto que representa la tabla 'trayectos_recorrido' de TransIt
/// </summary>
public class TrayectosRecorridoDto
{
    public int Id { get; set; }
    public int IdTrayecto { get; set; }
    public int IdPuntoControl { get; set; }
    public int IdTipoRecorrido { get; set; }
    public int IdSentido { get; set; }
    public int Orden { get; set; }
    public int TiempoParada { get; set; }
    public int TiempoSiguienteParada { get; set; }
    public int RegulationOffset { get; set; }
}