using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;

public class ControlPointDto
{
    [BsonId] [BsonElement("_id")] public ObjectId Id { get; set; } = ObjectId.GenerateNewId();

    [BsonElement("external_id")]
    [BsonRepresentation(BsonType.Int32)]
    public int ExternalId { get; set; }

    [BsonElement("denomination")]
    [BsonRepresentation(BsonType.String)]
    public string Denomination { get; set; } = string.Empty;

    [BsonElement("nemonic")]
    [BsonRepresentation(BsonType.String)]
    public string Nemonic { get; set; } = string.Empty;

    [BsonElement("mie_nemonic")]
    [BsonRepresentation(BsonType.String)]
    public string MieNemonic { get; set; } = string.Empty;

    [BsonElement("mie_nemonics_external_system")]
    public string[] MieNemonicsExternalSystem { get; set; } = [];

    public static string GetCollectionName()
    {
        return "Control_Points";
    }
}