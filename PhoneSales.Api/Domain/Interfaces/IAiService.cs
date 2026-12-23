using Google.GenAI.Interactions.Models.Interactions;

namespace PhoneSales.Api.Domain.Interfaces;

public interface IAiService
{
    Task<TextDelta?> GenerateResponseAsync(string prompt);
}
