using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using MongoDB.Bson;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;

public static class CvRelationMapper
{
    public static CvRelationDto ToDto(this CvRelationEntity entity)
    {
        return new CvRelationDto
        {
            Id = ObjectId.TryParse(entity.Id, out var parsedId) ? parsedId : ObjectId.GenerateNewId(),
            AvgDuration = entity.AvgDuration,
            Direction = entity.Direction.ToString(),
            From = entity.From,
            To = entity.To,
            Line = entity.Line,
            SampleSize = entity.SampleSize
        };
    }

    public static CvRelationEntity ToDomain(this CvRelationDto dto)
    {
        return new CvRelationEntity
        {
            Id = dto.Id.ToString(),
            AvgDuration = dto.AvgDuration,
            Direction = Enum.TryParse<Direction>(dto.Direction, true, out var parsed)
                ? parsed
                : Direction.Unknown,
            From = dto.From,
            To = dto.To,
            Line = dto.Line,
            SampleSize = dto.SampleSize
        };
    }
}