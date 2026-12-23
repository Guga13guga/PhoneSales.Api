using Google.GenAI.Interactions.Models.Interactions;
using PhoneSales.Api.Domain.Dtos.Ai;

namespace PhoneSales.Api.Domain.Interfaces;

public interface IAiService
{
    Task<AiResponse> GenerateResponseAsync(string prompt, string? systemPrompt, string? interactionId, bool? enableStreasming);
}
