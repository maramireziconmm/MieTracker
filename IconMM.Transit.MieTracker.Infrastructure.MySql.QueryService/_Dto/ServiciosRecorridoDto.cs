namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Dto;

/// <summary>
///     Dto que representa la tabla 'servicios_recorrido' de TransIt
/// </summary>
public class ServiciosRecorridoDto
{
    public int Id { get; set; }
    public int IdServicio { get; set; }
    public int IdPuntoControl { get; set; }
    public int IdTipoRecorrido { get; set; }
    public int ControlType { get; set; }
    public int TrainRouteType { get; set; }
    public int Orden { get; set; }
    public string ClaveTecnica { get; set; } = string.Empty;
    public DateTime HoraLlegadaTeorica { get; set; }
    public DateTime HoraLlegadaVigente { get; set; }
    public DateTime HoraSalidaTeorica { get; set; }
    public DateTime HoraSalidaVigente { get; set; }
    public int TiempoParada { get; set; }
    public int TiempoSiguienteParada { get; set; }
    public int ViaLlegadaTeorica { get; set; }
    public int ViaLlegadaVigente { get; set; }
    public int ViaSalidaTeorica { get; set; }
    public int ViaSalidaVigente { get; set; }
    public bool Entrado { get; set; }
    public bool Salido { get; set; }
}