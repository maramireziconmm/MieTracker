namespace IconMM.Transit.MieTracker.Infrastructure.MySql.QueryService._Dto;

public class TransactTableDto
{
    public string Id { get; set; } = string.Empty;
    public string Tabla { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}