using IconMM.Transit.MieTracker.Domain.Entities;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;

public sealed record TrainEntryEventDto(
    TrainEntity Train,
    TrackEntity Track
);