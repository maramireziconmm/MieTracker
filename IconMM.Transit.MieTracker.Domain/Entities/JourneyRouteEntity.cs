using IconMM.Transit.MieTracker.Domain.Attributes;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Entities;

public sealed class JourneyRouteEntity : HashableEntity
{
    [ExcludedFromHash]
    public string Id { get; set; } = string.Empty;
    public int ExternalId { get; set; }
    public int ExternalJourneyId { get; set; }
    public int ExternalControlPointId { get; set; }
    public JourneyTourType TourType { get; set; }
    public Direction Direction { get; set; }
    public int Order { get; set; }
    public int TimeStopped { get; set; }
    public int TimeNextStop { get; set; }
    public int RegulationOffset { get; set; }
}