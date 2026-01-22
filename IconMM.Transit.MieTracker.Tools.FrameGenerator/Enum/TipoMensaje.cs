using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace IconMM.Transit.MieTracker.Tools.FrameGenerator.Enum;

public enum TipoMensaje
{
    [BsonRepresentation(BsonType.Int32)]
    AltaCTC = 1,
    
    [BsonRepresentation(BsonType.Int32)]
    BajaCTC = 2,
    
    [BsonRepresentation(BsonType.Int32)]
    Ocupacion = 4,
    
    [BsonRepresentation(BsonType.Int32)]
    Liberacion = 5,
    
    [BsonRepresentation(BsonType.Int32)]
    Proyeccion = 6
}