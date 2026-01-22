using IconMM.Transit.MieTracker.Domain.Attributes;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Entities;

public sealed class TrainEntity : HashableEntity
{
    [ExcludedFromHash]
    public string Id { get; set; } = string.Empty;
    public int ExternalId { get; set; }
    public int ExternalJourneyId { get; set; }
    public TrainControlType ControlType { get; set; }
    public Direction Direction { get; set; }
    public string TechnicalKey { get; set; } = string.Empty;
    public string MieKey { get; set; } = string.Empty;
    public DateTime StartAt { get; set; }
    public DateTime TechnicalStartAt { get; set; }
    public DateTime EndAt { get; set; }
    public int ExternalCurrentTrackId { get; set; }
    public bool IsScheduleForStabling { get; set; }
    
    [ExcludedFromHash]
    public List<TrainRouteEntity> Routes { get; set; } = [];
}