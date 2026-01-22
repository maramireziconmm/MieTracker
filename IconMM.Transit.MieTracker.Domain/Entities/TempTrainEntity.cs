using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Entities;

public class TempTrainEntity
{
    public string Id { get; set; } = string.Empty;
    public Direction TempDirection { get; set; }
    public Direction OriginalDirection { get; set; }
    public string TechnicalKey { get; set; } = string.Empty;
    public string TrackNemonic { get; set; } = string.Empty;
    public string ControlPointMieNemonic { get; set; } = string.Empty;
    public int ExternalJourneyId { get; set; }
}