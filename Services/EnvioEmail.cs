

using MailKit.Net.Smtp;
using MimeKit;

namespace Prueba_de_Preseleccion.Services
{
    public class EnvioEmail
    {
        // Método para enviar un correo
        public void SendEmail(string recipient, string subject, string message)
        {
    // Obtener las credenciales desde las variables de entorno
    string usuario = Environment.GetEnvironmentVariable("GMAIL_USER");
    string password = Environment.GetEnvironmentVariable("GMAIL_APP_PASSWORD");

    // Verificar que las credenciales estén configuradas
    if (string.IsNullOrWhiteSpace(usuario) ||
        string.IsNullOrWhiteSpace(password))
    {
        throw new Exception("No se configuraron las credenciales del correo.");
    }

    var email = new MimeMessage();

    // Configurar remitente y destinatario
    email.From.Add(
        new MailboxAddress("Sistema de Clientes", usuario)
    );

    email.To.Add(MailboxAddress.Parse(recipient));

    // Configurar asunto y contenido
    email.Subject = subject;

    email.Body = new TextPart("plain")
    {
        Text = message
    };

    // Enviar correo mediante Gmail
    using (var smtp = new SmtpClient())
    {
        smtp.Connect(
            "smtp.gmail.com",
            587,
            MailKit.Security.SecureSocketOptions.StartTls
        );

        // Autenticación con Gmail
        smtp.Authenticate(usuario, password);

        // Enviar correo
        smtp.Send(new SmtpSendRequest(email));

        smtp.Disconnect(true);
    }
}
    }
}
