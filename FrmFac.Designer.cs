
namespace Prueba_de_Preseleccion;

partial class FrmFac
{
    private System.ComponentModel.IContainer components = null;

    //Declaración Controles
    private System.Windows.Forms.Label lblTitulo;
    private System.Windows.Forms.Label lblFactura;
    private System.Windows.Forms.TextBox txtNumeroFactura;
    private System.Windows.Forms.Button btnConsultar;
    private System.Windows.Forms.Button btnProcesar;
    private System.Windows.Forms.DataGridView dgvCliente;
    private System.Windows.Forms.Label lblResultado;

    // Liberar recursos
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    // Configuración de los controles
    private void InitializeComponent()
    {
        this.lblTitulo = new System.Windows.Forms.Label();
        this.lblFactura = new System.Windows.Forms.Label();
        this.txtNumeroFactura = new System.Windows.Forms.TextBox();
        this.btnConsultar = new System.Windows.Forms.Button();
        this.btnProcesar = new System.Windows.Forms.Button();
        this.dgvCliente = new System.Windows.Forms.DataGridView();
        this.lblResultado = new System.Windows.Forms.Label();

        ((System.ComponentModel.ISupportInitialize)(this.dgvCliente)).BeginInit();
        this.SuspendLayout();

        // Título
        this.lblTitulo.AutoSize = true;
        this.lblTitulo.Font = new System.Drawing.Font(
            "Segoe UI", 16F, System.Drawing.FontStyle.Bold);
        this.lblTitulo.Location = new System.Drawing.Point(250, 25);
        this.lblTitulo.Text = "GESTIÓN DE RECORDATORIOS";

        // Etiqueta de factura
        this.lblFactura.AutoSize = true;
        this.lblFactura.Location = new System.Drawing.Point(50, 100);
        this.lblFactura.Text = "Número de factura:";

        // Campo de factura
        this.txtNumeroFactura.Location = new System.Drawing.Point(180, 97);
        this.txtNumeroFactura.Size = new System.Drawing.Size(200, 27);

        // Botón consultar
        this.btnConsultar.Location = new System.Drawing.Point(400, 95);
        this.btnConsultar.Size = new System.Drawing.Size(120, 30);
        this.btnConsultar.Text = "Consultar";

        // Tabla de clientes
        this.dgvCliente.Location = new System.Drawing.Point(50, 150);
        this.dgvCliente.Size = new System.Drawing.Size(700, 180);
        this.dgvCliente.AutoSizeColumnsMode =
            System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvCliente.ReadOnly = true;
        this.dgvCliente.AllowUserToAddRows = false;
        this.dgvCliente.SelectionMode =
            System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

        // Botón procesar
        this.btnProcesar.Location = new System.Drawing.Point(50, 355);
        this.btnProcesar.Size = new System.Drawing.Size(160, 35);
        this.btnProcesar.Text = "Enviar recordatorio";

        // Resultado
        this.lblResultado.AutoSize = true;
        this.lblResultado.Location = new System.Drawing.Point(50, 405);
        this.lblResultado.Text = "Resultado de la operación:";

        // Configuración del formulario
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(800, 460);

        this.Controls.Add(this.lblTitulo);
        this.Controls.Add(this.lblFactura);
        this.Controls.Add(this.txtNumeroFactura);
        this.Controls.Add(this.btnConsultar);
        this.Controls.Add(this.dgvCliente);
        this.Controls.Add(this.btnProcesar);
        this.Controls.Add(this.lblResultado);

        this.Text = "Gestión de recordatorios";

        ((System.ComponentModel.ISupportInitialize)(this.dgvCliente)).EndInit();
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
