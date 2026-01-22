using IconMM.Transit.MieTracker.Domain.Attributes;
using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Entities;

public sealed class TrainRouteEntity : HashableEntity
{
    [ExcludedFromHash]
    public string Id { get; set; } = string.Empty;
    public int ExternalId { get; set; }
    public int ExternalTrainId { get; set; }
    public int ExternalControlPointId { get; set; }
    public int ExternalRouteTypeId { get; set; }
    public TrainControlType ControlType { get; set; }
    public TrainRouteType TrainRouteType { get; set; }
    public int Order { get; set; }
    public string TechnicalKey { get; set; } = string.Empty;
    public DateTime TheoreticalArrival { get; set; }
    public DateTime CurrentArrival { get; set; }
    public DateTime TheoreticalDeparture { get; set; }
    public DateTime CurrentDeparture { get; set; }
    public int TimeStopped { get; set; }
    public int TimeNextStop { get; set; }
    public int ExternalTheoreticalArrivalTrackId { get; set; }
    public int ExternalCurrentArrivalTrackId { get; set; }
    public int ExternalTheoreticalDepartureTrackId { get; set; }
    public int ExternalCurrentDepartureTrackId { get; set; }
    public bool HasEntered { get; set; }
    public bool HasExited { get; set; }
}