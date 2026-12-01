
using System;
using System.Collections.Generic;
using System.Windows.Forms;

using Prueba_de_Preseleccion.BD;
using Prueba_de_Preseleccion.Services;
using Prueba_de_Preseleccion.Models;

using ClientOperations = OpClient.BD.OpClient;
using InvoiceOperations = OpFacClient.BD.OpFacClient;

namespace Prueba_de_Preseleccion;

public partial class FrmFac : Form
{
    // Objetos para conectar las operaciones del sistema
    private readonly ConnectionBD _connection;
    private readonly ClientOperations _clientOperations;
    private readonly InvoiceOperations _invoiceOperations;
    private readonly EnvioEmail _emailService;
    private readonly ClientService _clientService;

    public FrmFac()
    {
        InitializeComponent();

        //Conexión con MongoDB
        _connection = new ConnectionBD();

        //Odotnet buildbjetos de operaciones
        _clientOperations = new ClientOperations(_connection);
        _invoiceOperations = new InvoiceOperations(_connection);

        // Crear servicio de correo
        _emailService = new EnvioEmail();

        // Crear servicio de clientes
        _clientService = new ClientService(
            _clientOperations,
            _invoiceOperations,
            _emailService
        );

        // Asociar eventos a los botones
        btnConsultar.Click += btnConsultar_Click;
        btnProcesar.Click += btnProcesar_Click;
    }

    // Consultar factura y mostrar los datos del cliente
    private void btnConsultar_Click(object sender, EventArgs e)
    {
       string invoiceNumber = txtNumeroFactura.Text.Trim();

    if (string.IsNullOrWhiteSpace(invoiceNumber))
    {
        MessageBox.Show("Ingrese el número de factura.");
        return;
    }

    Client client = _clientService.GetClientByInvoice(invoiceNumber);

    if (client == null)
    {
        dgvCliente.DataSource = null;
        MessageBox.Show("No se encontró la factura o el cliente.");
        return;
    }

    dgvCliente.DataSource = new List<Client> { client };

    if (dgvCliente.Columns["Id"] != null)
    {
        dgvCliente.Columns["Id"].Visible = false;
    }

    lblResultado.Text = "Cliente encontrado correctamente."; 
    }

    // Procesar el recordatorio del cliente
    private void btnProcesar_Click(object sender, EventArgs e)
    {
        string invoiceNumber = txtNumeroFactura.Text.Trim();

        if (string.IsNullOrWhiteSpace(invoiceNumber))
        {
            MessageBox.Show("Ingrese el número de factura.");
            return;
        }

        try
        {
            string result = _clientService.UpdateClientStatus(invoiceNumber);

            lblResultado.Text = result;
            MessageBox.Show(result);

            // Actualizar la información del cliente
            btnConsultar_Click(sender, e);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error al procesar el recordatorio: " + ex.Message);
        }
    }
}

