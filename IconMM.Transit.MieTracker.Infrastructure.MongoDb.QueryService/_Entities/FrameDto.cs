using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;

public class FrameDto
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public ObjectId Id { get; set; } = ObjectId.GenerateNewId();

    [BsonElement("content")] public string Content { get; set; } = "";

    [BsonElement("hash")] public string Hash { get; set; } = "";

    [BsonElement("created_at")] public DateTime CreatedAt { get; set; }

    [BsonElement("mie_id")] public string? MieId { get; set; }

    [BsonElement("client_name")] public string? ClientName { get; set; }

    public static string GetCollectionName()
    {
        return "Frame";
    }
}