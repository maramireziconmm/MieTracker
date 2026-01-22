using IconMM.Transit.MieTracker.Domain.Enums;

namespace IconMM.Transit.MieTracker.Domain.Entities;

public class GarageLockInEntity
{
    public string Id { get; set; } = string.Empty;
    public string TechnicalKey { get; set; } = string.Empty;
    public Direction Direction { get; set; }
    public string GarageDenomination { get; set; } = string.Empty;

    public string TrackDenomination { get; set; } = string.Empty;
}