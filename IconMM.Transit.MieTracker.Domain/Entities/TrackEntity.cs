using IconMM.Transit.MieTracker.Domain.Attributes;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Entities;

public sealed class TrackEntity : HashableEntity
{
    [ExcludedFromHash]
    public string Id { get; set; } = string.Empty;
    public int ExternalId { get; set; }
    public string Denomination { get; set; } = string.Empty;
    public int ExternalSystemId { get; set; }
    public int ExternalControlPointId { get; set; }
    public bool IsEnabled { get; set; }
    public TrackType TrackType { get; set; }
    public Direction Direction { get; set; }
    public int TrackPosition { get; set; }
    public int DefinedDuration { get; set; }
    public int SecurityTime { get; set; }
}