using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;

public class ErrorFrameDto
{
    [BsonId] [BsonElement("_id")] public ObjectId Id { get; set; } = ObjectId.GenerateNewId();

    [BsonElement("frame")]
    [BsonRepresentation(BsonType.String)]
    public string Frame { get; set; } = string.Empty;

    [BsonElement("error")]
    [BsonRepresentation(BsonType.String)]
    public string Error { get; set; } = string.Empty;

    public static string GetCollectionName()
    {
        return "Error_Frames";
    }
}