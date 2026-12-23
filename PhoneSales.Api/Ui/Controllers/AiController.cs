using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PhoneSales.Api.Domain.Interfaces;

namespace PhoneSales.Api.Ui.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AiController : ControllerBase
{
    private readonly IAiService _aiService;

    public AiController(IAiService aiService)
    {
        _aiService = aiService;
    }

    [HttpGet("generate")]
    public async Task<IActionResult> GenerateResponse(string prompt,string? systemPrompt, string? interactionId, bool? enableStreasming)
    {
        var response = await _aiService.GenerateResponseAsync(prompt, systemPrompt, interactionId, enableStreasming);
        if (response == null)
        {
            return NotFound();
        }
        return Ok(response);
    }
}
