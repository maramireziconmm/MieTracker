namespace IconMM.Transit.MieTracker.Domain.Entities;

public sealed class ControlPointEntity
{
    public string Id { get; set; } = string.Empty;
    public int ExternalId { get; set; }
    public string Denomination { get; set; } = string.Empty;
    public string Nemonic { get; set; } = string.Empty;
    public string MieNemonic { get; set; } = string.Empty;
    public string[] MieNemonicsExternalSystem { get; set; } = [];
}