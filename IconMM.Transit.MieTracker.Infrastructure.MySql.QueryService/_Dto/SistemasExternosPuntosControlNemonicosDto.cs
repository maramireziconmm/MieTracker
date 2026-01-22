namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Dto;

public class SistemasExternosPuntosControlNemonicosDto
{
    public int Id { get; set; }
    public int IdPuntoControl { get; set; }
    public string Nemonico { get; set; } = string.Empty;
}