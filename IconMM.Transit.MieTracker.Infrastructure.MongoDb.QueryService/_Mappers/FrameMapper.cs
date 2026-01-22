using IconMM.Transit.MieTracker.Domain.Entities;
using IconMM.Transit.MieTracker.Domain.Enums;
using IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;
using MongoDB.Bson;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Mappers;

public static class MongoMapper
{
    public static FrameDto ToDto(this FrameEntity entity)
    {
        return new FrameDto
        {
            Id = ObjectId.TryParse(entity.Id, out var parsedId) ? parsedId : ObjectId.GenerateNewId(),
            Hash = entity.Hash,
            Content = entity.Content,
            CreatedAt = entity.CreatedAt.ToUniversalTime(),
            MieId = entity.MieId,
            ClientName = entity.ClientName.ToString()
        };
    }

    public static FrameEntity ToDomain(this FrameDto dto)
    {
        return new FrameEntity
        {
            Id = dto.Id.ToString(),
            Content = dto.Content,
            CreatedAt = dto.CreatedAt.ToLocalTime(),
            MieId = dto.MieId ?? "",
            ClientName = Enum.TryParse<ClientName>(dto.ClientName,
                true, out var clientName)
                ? clientName
                : ClientName.Unknown
        };
    }
}