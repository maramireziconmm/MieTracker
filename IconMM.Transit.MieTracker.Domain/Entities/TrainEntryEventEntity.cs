namespace IconMM.Transit.MieTracker.Domain.Entities;

public sealed class TrainEntryEventEntity
{
    public required TrainEntity Train { get; set; }
    public required TrackEntity Track { get; set; }
}