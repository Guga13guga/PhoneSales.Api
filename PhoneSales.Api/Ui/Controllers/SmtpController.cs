using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PhoneSales.Api.Domain.Interfaces;

namespace PhoneSales.Api.Ui.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SmtpController : ControllerBase
{
    private readonly ISmtpService _smtpService;
    public SmtpController(ISmtpService smtpService)
    {
        _smtpService = smtpService;
    }

    [HttpPost("send-email")]
    public IActionResult SendEmail(string subject, string body, List<string> recipients)
    {
        if (string.IsNullOrEmpty(subject) || string.IsNullOrEmpty(body) || recipients == null || !recipients.Any())
        {
            return BadRequest("Invalid email request.");
        }
        var result = _smtpService.SendMessage(subject, body, recipients);
        return Ok(result);
    }
}
