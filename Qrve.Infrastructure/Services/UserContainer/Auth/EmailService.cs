using Qrve.Application.Interfaces.Services.UserContainer.Auth;
using System.Net;
using System.Net.Mail;

namespace Qrve.Infrastructure.Services.UserContainer.Auth;
public class EmailService : IEmailService
{
    public async Task<bool> SendEmailAsync(string to, string subject, string body)
    {
        try
        {
            var mail = new MailMessage();
            mail.To.Add(to);
            mail.Subject = subject;
            mail.Body = body;
            mail.IsBodyHtml = false;
            mail.From = new MailAddress("koray.renkligill@gmail.com");

            using var smtp = new SmtpClient("sandbox.smtp.mailtrap.io", 2525)
            {
                Credentials = new NetworkCredential("6213166fa09e8f", "409d354b94c497"),
                EnableSsl = true
            };

            await smtp.SendMailAsync(mail);
            return true;
        }
        catch
        {
            return false;
        }
    }
}
