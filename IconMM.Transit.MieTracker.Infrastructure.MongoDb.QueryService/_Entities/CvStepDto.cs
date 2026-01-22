using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;

public class CvStepDto
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public ObjectId Id { get; set; } = ObjectId.GenerateNewId();

    [BsonElement("train")]
    [BsonRepresentation(BsonType.String)]
    public string Train { get; set; } = string.Empty;

    [BsonElement("Cv_Start")]
    [BsonRepresentation(BsonType.String)]
    public string CvStart { get; set; } = string.Empty;

    [BsonElement("Cv_Type")]
    [BsonRepresentation(BsonType.String)]
    public string CvType { get; set; } = string.Empty;

    [BsonElement("Direction")]
    [BsonRepresentation(BsonType.String)]
    public string Direction { get; set; } = string.Empty;

    [BsonElement("Line")]
    [BsonRepresentation(BsonType.String)]
    public string Line { get; set; } = string.Empty;

    [BsonElement("DateTime")] public DateTime DateTime { get; set; }

    public static string GetCollectionName()
    {
        return "Analyzer_Steps";
    }
}