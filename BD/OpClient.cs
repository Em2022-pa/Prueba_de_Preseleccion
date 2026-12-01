
using MongoDB.Driver;
using Prueba_de_Preseleccion.BD;
using Prueba_de_Preseleccion.Models;

namespace OpClient.BD
{
    // Clase de operaciones
    public class OpClient
    {
        // Almacena datos de los clientes
        private readonly IMongoCollection<Client> _clients;

        // Constructor
        public OpClient(ConnectionBD context)
        {
            
            _clients = context.GetCollection<Client>("Clients");
        }

        // Consultar clientes
        public List<Client> GetAll()
        {
            return _clients.Find(client => true).ToList();
        }

        // Consultar cliente por su ID
        public Client GetById(string id)
        {
            return _clients.Find(client => client.Id == id).FirstOrDefault();
        }

        // Registrar un cliente
        public void Create(Client client)
        {
            _clients.InsertOne(client);
        }

        // Actualizar la información de un cliente
        public void Update(Client client)
        {
            _clients.ReplaceOne(
                item => item.Id == client.Id,
                client
            );
        }

        // Eliminar un cliente
        public void Delete(string id)
        {
            _clients.DeleteOne(client => client.Id == id);
        }
    }
}
