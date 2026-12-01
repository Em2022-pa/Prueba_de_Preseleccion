

using OpFacturaOperations = OpFacClient.BD.OpFacClient;
using OpClientOperations = OpClient.BD.OpClient;
using Prueba_de_Preseleccion.Models;
using Prueba_de_Preseleccion.Services;

namespace Prueba_de_Preseleccion.Services
{
    // Proceso entre clientes y facturas
    public class ClientService
    {
        // Objetos para realizar operaciones en MongoDB
        private readonly OpClientOperations _clientOperations;
        private readonly OpFacturaOperations _invoiceOperations;
        private readonly EnvioEmail _emailService;

        // Constructor
        public ClientService(
            OpClientOperations clientOperations,
    OpFacturaOperations invoiceOperations,
    EnvioEmail emailService)
{
    _clientOperations = clientOperations;
    _invoiceOperations = invoiceOperations;
    _emailService = emailService;
    }

        // Consultar factura por número
        public FacturaCliente GetInvoice(string invoiceNumber)
        {
            return _invoiceOperations.GetByInvoiceNumber(invoiceNumber);
        }

        // Consultar el cliente relacionado con una factura
        public Client GetClientByInvoice(string invoiceNumber)
        {
            // Buscar factura
            var invoice = _invoiceOperations.GetByInvoiceNumber(invoiceNumber);

            // Verificar si existe la factura
            if (invoice == null)
            {
                return null;
            }

            // Buscar el cliente 
            return _clientOperations.GetById(invoice.ClientId);
        }
        // Actualizar estado del cliente 
public string UpdateClientStatus(string invoiceNumber)
{
     // Buscar cliente 
     /*
    var client = GetClientByInvoice(invoiceNumber);

    if (client == null)
    {
        return "No se encontró la factura o el cliente.";
    }

    string subject;
    string message;
    string newStatus;

    //Estado actual del cliente
    if (client.Status == "Primerrecordatorio")
    {
        subject = "Segundo recordatorio";
        message = $"Hola {client.Name}, su cuenta ha pasado al segundo recordatorio.";
        newStatus = "Segundorecordatorio";
    }
    else if (client.Status == "Segundorecordatorio")
    {
        subject = "Aviso de desactivación";
        message = $"Hola Buen dia {client.Name}, le informamos que su cuenta será desactivada.";
        newStatus = "Desactivado";
    }
    else if (client.Status == "Desactivado")
    {
        return "El cliente ya está desactivado.";
    }
    else
    {
        return "El estado del cliente no es válido.";
    }

    try
    {
        // Enviar el correo antes de actualizar el estado
        _emailService.SendEmail(client.Email, subject, message);

        // Actualizar estado del cliente
        client.Status = newStatus;
        _clientOperations.Update(client);

        return "Correo enviado y estado actualizado correctamente: " + newStatus;
    }
    catch (Exception ex)
    {
        return "No se pudo enviar el correo o actualizar el estado: " + ex.Message;
    }*/


    // Buscar cliente
    var client = GetClientByInvoice(invoiceNumber);

    if (client == null)
    {
        return "No se encontró la factura o el cliente.";
    }

    string subject;
    string message;
    string newStatus;

    // Verificar estado actual del cliente
    if (client.Status == "primerrecordatorio")
    {
        subject = "Segundo recordatorio";
        message = $"Hola {client.Name}, su cuenta ha pasado al Segundo Recordatorio.";
        newStatus = "Segundorecordatorio";
    }
    else if (client.Status == "Segundorecordatorio")
    {
        subject = "Aviso de desactivación";
        message = $"Hola {client.Name}, le informamos que su cuenta será desactivada.";
        newStatus = "desactivado";
    }
    else if (client.Status == "desactivado")
    {
        return "El cliente ya está desactivado.";
    }
    else
    {
        return "El estado del cliente no es válido.";
    }

    try
    {
        // Enviar correo
        _emailService.SendEmail(client.Email, subject, message);

        // Actualizar estado
        client.Status = newStatus;
        _clientOperations.Update(client);

        return "Correo enviado y estado actualizado correctamente: " + newStatus;
    }
    catch (Exception ex)
    {
        return "No se pudo enviar el correo o actualizar el estado: " + ex.Message;
    }
}

    }

    } 
    


