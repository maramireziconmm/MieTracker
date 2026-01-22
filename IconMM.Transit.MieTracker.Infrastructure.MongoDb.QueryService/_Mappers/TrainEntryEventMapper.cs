using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;

public static class TrainEntryEventMapper
{
    public static TrainEntryEventDto ToDto(this TrainEntryEventEntity entity)
    {
        return new TrainEntryEventDto(
            entity.Train,
            entity.Track
        );
    }

    public static TrainEntryEventEntity ToDomain(this TrainEntryEventDto dto)
    {
        return new TrainEntryEventEntity
        {
            Train = dto.Train,
            Track = dto.Track
        };
    }
}