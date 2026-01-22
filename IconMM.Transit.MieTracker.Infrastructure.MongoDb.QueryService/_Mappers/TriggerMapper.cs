using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using MongoDB.Bson;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;

public static class TriggerMapper
{
    public static TriggerDto ToDto(this TriggerEntity entity)
    {
        if (!ObjectId.TryParse(entity.Id, out var parsedId)) parsedId = ObjectId.GenerateNewId();

        return new TriggerDto
        {
            Id = parsedId,
            ExternalSystemId = entity.ExternalSystemId,
            TrackDeno = entity.TrackDeno,
            ExternalSystemEventType = entity.ExternalSystemEventType.ToString(),
            Direction = entity.Direction.ToString(),
            EventToGenerateNemonic = entity.EventToGenerateNemonic,
            ServerNemonic = entity.ServerNemonic,
            ServerDeno = entity.ServerDeno,
            ControlPointNemonicDestination = entity.ControlPointNemonicDestination,
            ControlPointIdDestination = entity.ControlPointIdDestination
        };
    }

    public static TriggerEntity ToDomain(this TriggerDto dto)
    {
        return new TriggerEntity
        {
            Id = dto.Id.ToString(),
            ExternalSystemId = dto.ExternalSystemId,
            TrackDeno = dto.TrackDeno,
            ExternalSystemEventType = Enum.TryParse<ExternalEventType>(dto.ExternalSystemEventType, true,
                out var parsedExternalEventType)
                ? parsedExternalEventType
                : ExternalEventType.Unknown,
            Direction = Enum.TryParse<Direction>(dto.Direction, true, out var parsedDir)
                ? parsedDir
                : Direction.Unknown,
            EventToGenerateNemonic = dto.EventToGenerateNemonic,
            ServerNemonic = dto.ServerNemonic,
            ServerDeno = dto.ServerDeno,
            ControlPointNemonicDestination = dto.ControlPointNemonicDestination,
            ControlPointIdDestination = dto.ControlPointIdDestination
        };
    }
}