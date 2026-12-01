using MongoDB.Driver;

namespace Prueba_de_Preseleccion.BD
{
    // Clase encargada de gestionar la conexión con MongoDB
    public class ConnectionBD
    {
        // Conexión con la BD
        private readonly IMongoDatabase _database; 

        // Met. Constructor 
        public ConnectionBD()
        {
            // Conexion del servidor 
            string connectionString = "mongodb://localhost:27017";

            // Creacion cliente
            var client = new MongoClient(connectionString); 

            // Seleccionar BD
            _database = client.GetDatabase("GesFacturacion");
        }

        // Obtener informacion BD
        public IMongoCollection<T> GetCollection<T>(string collectionName) //ERROR
        {
            return _database.GetCollection<T>(collectionName);
        }
    }
}
