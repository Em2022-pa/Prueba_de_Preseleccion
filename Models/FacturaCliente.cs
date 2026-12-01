
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Prueba_de_Preseleccion.Models
{
    public class FacturaCliente
    {
        // Identificador de la factura en MongoDB
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        // Id del cliente al que pertenece la factura
        public string ClientId { get; set; }

        // Número de la factura
        public string InvoiceNumber { get; set; }
    }
}
