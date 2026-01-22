using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Entities;

public sealed class CvRelationEntity
{
    public string Id { get; set; } = string.Empty;
    public int SampleSize { get; set; }
    public string Line { get; set; } = string.Empty;
    public Direction Direction { get; set; }
    public string From { get; set; } = string.Empty;
    public string To { get; set; } = string.Empty;
    public int AvgDuration { get; set; }
}