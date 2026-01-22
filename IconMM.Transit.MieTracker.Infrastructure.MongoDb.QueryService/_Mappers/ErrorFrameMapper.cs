using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using MongoDB.Bson;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;

public static class ErrorFrameMapper
{
    public static ErrorFrameDto ToDto(this ErrorFrameEntity entity)
    {
        return new ErrorFrameDto
        {
            Id = ObjectId.TryParse(entity.Id, out var parsedId) ? parsedId : ObjectId.GenerateNewId(),
            Error = entity.Error,
            Frame = entity.Frame
        };
    }

    public static ErrorFrameEntity ToDomain(this ErrorFrameDto dto)
    {
        return new ErrorFrameEntity
        {
            Id = dto.Id.ToString(),
            Error = dto.Error,
            Frame = dto.Frame
        };
    }
}