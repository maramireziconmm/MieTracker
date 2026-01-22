using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;

public class MieDto
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    //entidad de la base de datos
    public ObjectId Id { get; set; } = ObjectId.GenerateNewId();

    [BsonElement("external_control_system")]
    public int ExternalControlSystem { get; set; }

    [BsonElement("denomination")] public string Denomination { get; set; } = string.Empty;

    [BsonElement("settings")] public Dictionary<string, string> Settings { get; set; } = new();


    [BsonElement("status")] public string Status { get; set; } = string.Empty;

    public static string GetCollectionName()
    {
        return "Mie";
    }
}