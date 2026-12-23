namespace PhoneSales.Api.Domain.Interfaces;

public interface ISmtpService
{
    string SendMessage(string subject, string body, List<string> recipients);
}
