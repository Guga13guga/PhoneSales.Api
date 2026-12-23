using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PhoneSales.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ConfigurationController : ControllerBase
{

    private readonly IConfiguration _configuration;

    public ConfigurationController(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    
    [HttpGet("{key}")]
    public IActionResult GetConfigurationValue(string key)
    {
        var value = _configuration[key];
        if (value == null)
        {
            return NotFound($"Configuration key '{key}' not found.");
        }
        return Ok(value);
    }
}
