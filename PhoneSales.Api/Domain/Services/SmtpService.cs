using PhoneSales.Api.Domain.Interfaces;
using System.Net;
using System.Net.Mail;

namespace PhoneSales.Api.Domain.Services;

public class SmtpService: ISmtpService
{
    public string SendMessage(string subject, string body, List<string> recipients)
    {
        string senderEmail = Environment.GetEnvironmentVariable("SENDER_EMAIL");
        string senderPassword = Environment.GetEnvironmentVariable("SENDER_PASSWORD")     ;
        string smtpAddress = Environment.GetEnvironmentVariable("SMTP_ADDRESS");
        var portNumber = 587;
        var smtpClient = new SmtpClient(smtpAddress, portNumber)
        {
            Credentials = new NetworkCredential(senderEmail, senderPassword),
            EnableSsl = true
        };

        foreach (var recipient in recipients)
        {
            var mailMessage = new MailMessage(senderEmail, recipient)
            {
                Body = body,
                Subject = subject,
                IsBodyHtml = true
            };
            try
            {
                smtpClient.Send(mailMessage);
            }
            catch (Exception ex)
            {
                return "Error sending email to " + recipient + ": " + ex.Message;
            }
            finally
            {
                mailMessage.Dispose();
            }
        }

        smtpClient.Dispose();

        return "Emails sent successfully.";
    }
}
