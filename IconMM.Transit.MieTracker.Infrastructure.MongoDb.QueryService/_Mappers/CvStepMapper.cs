using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using MongoDB.Bson;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;

public static class CvStepMapper
{
    public static CvStepDto ToDto(this CvStepEntity entity)
    {
        return new CvStepDto
        {
            Id = ObjectId.TryParse(entity.Id, out var parsedId) ? parsedId : ObjectId.GenerateNewId(),
            DateTime = entity.DateTime.ToUniversalTime(),
            CvStart = entity.CvStart,
            CvType = entity.CvType,
            Line = entity.Line,
            Direction = entity.Direction,
            Train = entity.Train
        };
    }

    public static CvStepEntity ToDomain(this CvStepDto dto)
    {
        return new CvStepEntity
        {
            Id = dto.Id.ToString(),
            DateTime = dto.DateTime.ToLocalTime(),
            CvStart = dto.CvStart,
            CvType = dto.CvType,
            Line = dto.Line,
            Direction = dto.Direction,
            Train = dto.Train
        };
    }
}