using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SuperPOS.API.Models
{
    public class AuditLog
    {
        // El ID en Mongo es un string hexadecimal largo y único (ObjectId)
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }

        public string Action { get; set; } = string.Empty; // Ej: "Created", "Deleted"
        public string EntityName { get; set; } = string.Empty; // Ej: "Product"
        public int EntityId { get; set; } // El ID del producto afectado (SQL ID)
        public DateTime Timestamp { get; set; } // Cuándo pasó

        // Aquí guardaremos datos extra flexibles.
        // BsonDocument permite guardar cualquier estructura JSON sin definirla antes.
        public BsonDocument? Changes { get; set; }
    }
}