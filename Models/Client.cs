
// Librerías
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

// Espacio de nombres donde se encuentra la clase Client
namespace Prueba_de_Preseleccion.Models
{
    public class Client
    {
        // Identificador del cliente en MongoDB
        [BsonId]

        // Manejo del ID como un string en C#
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        // Nombre
        public string Name { get; set; }

        // Correo electrónico
        public string Email { get; set; }

        //Teléfono
        public string Phone { get; set; }

        // Estado
        public string Status { get; set; }
    }
}
