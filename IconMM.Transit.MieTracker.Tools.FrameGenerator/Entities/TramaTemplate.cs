using IconMM.Transit.MieTracker.Tools.FrameGenerator.Enum;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace IconMM.Transit.MieTracker.Tools.FrameGenerator.Entities;

public class TramaTemplate
{
    [BsonId]
    public ObjectId Id { get; set; }
    
    [BsonElement("nombre")]
    public string Nombre { get; set; } = string.Empty;
    
    [BsonElement("descripcion")]
    public string Descripcion { get; set; } = string.Empty;
    
    [BsonElement("tipo_mensaje")]
    [BsonRepresentation(BsonType.Int32)]
    public TipoMensaje TipoMensaje { get; set; }
    
    [BsonElement("numero_tren")]
    public string NumeroTren { get; set; } = string.Empty;
    
    [BsonElement("estacion")]
    public string Estacion { get; set; } = string.Empty;
    
    [BsonElement("objeto")]
    public string Objeto { get; set; } = string.Empty;
    
    [BsonElement("direccion")]
    public string Direccion { get; set; } = string.Empty;
    
    [BsonElement("created_at")]
    public DateTime CreatedAt { get; set; }
    
    [BsonElement("uso_count")]
    public int UsoCount { get; set; }
    
    [BsonElement("last_used")]
    public DateTime? LastUsed { get; set; }
}