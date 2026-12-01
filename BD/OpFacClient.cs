
using MongoDB.Driver;
using Prueba_de_Preseleccion.BD;
using Prueba_de_Preseleccion.Models;

namespace OpFacClient.BD
{
    //Consultar las facturas
    public class OpFacClient
    {
        //Facturas almacenadas en MongoDB
        private readonly IMongoCollection<FacturaCliente> _facturas;

        // Constructor
        public OpFacClient(ConnectionBD context)
        {
            // Obtener facturas
            _facturas = context.GetCollection<FacturaCliente>("Facturas");
        }

        // Consultar todas las facturas
        public List<FacturaCliente> GetAll()
        {
            return _facturas.Find(factura => true).ToList();
        }

        // Consultar una factura por su número
        public FacturaCliente GetByInvoiceNumber(string invoiceNumber)
        {
            return _facturas.Find(
                factura => factura.InvoiceNumber == invoiceNumber
            ).FirstOrDefault();
        }
    }
}
