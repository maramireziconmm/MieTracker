using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace IconMM.Transit.MieTracker.Infrastructure.MongoDb.QueryService._Entities;

public class TableSyncStatusDto
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public ObjectId Id { get; set; } = ObjectId.GenerateNewId();

    [BsonElement("table_name")] public string TableName { get; set; } = string.Empty;

    [BsonElement("last_update")]
    [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
    public DateTime LastUpdate { get; set; }

    public static string GetCollectionName()
    {
        return "Table_Sync_Status";
    }
}