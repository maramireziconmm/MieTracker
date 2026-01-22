using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using MongoDB.Bson;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;

public static class TrainGarageLockInMapper
{
    public static GarageLockInDto ToDto(this GarageLockInEntity entity)
    {
        var id = ObjectId.TryParse(entity.Id, out var parsedId)
            ? parsedId
            : ObjectId.GenerateNewId();

        return new GarageLockInDto
        {
            Id = id,
            TechnicalKey = entity.TechnicalKey,
            Direction = (int)entity.Direction,
            GarageLockInDenomination = entity.GarageDenomination,
            TrackDenomination = entity.TrackDenomination
        };
    }

    public static GarageLockInEntity ToEntity(this GarageLockInDto dto)
    {
        return new GarageLockInEntity
        {
            Id = dto.Id == ObjectId.Empty ? string.Empty : dto.Id.ToString(),
            TechnicalKey = dto.TechnicalKey,
            Direction = (Direction)dto.Direction,
            GarageDenomination = dto.GarageLockInDenomination,
            TrackDenomination = dto.TrackDenomination
        };
    }
}