using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;

public class CvRelationDto
{
    [BsonId] [BsonElement("_id")] public ObjectId Id { get; set; } = ObjectId.GenerateNewId();

    [BsonElement("sample_size")]
    [BsonRepresentation(BsonType.Int32)]
    public int SampleSize { get; set; }

    [BsonElement("line")]
    [BsonRepresentation(BsonType.String)]
    public string Line { get; set; } = string.Empty;

    [BsonElement("dir")]
    [BsonRepresentation(BsonType.String)]
    public string Direction { get; set; } = string.Empty;

    [BsonElement("from")]
    [BsonRepresentation(BsonType.String)]
    public string From { get; set; } = string.Empty;

    [BsonElement("to")]
    [BsonRepresentation(BsonType.String)]
    public string To { get; set; } = string.Empty;

    [BsonElement("avg_duration")]
    [BsonRepresentation(BsonType.Int32)]
    public int AvgDuration { get; set; }

    public static string GetCollectionName()
    {
        return "cv_relations";
    }
}