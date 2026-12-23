using Google.GenAI.Interactions.Models.Interactions;

namespace PhoneSales.Api.Domain.Interfaces;

public interface IAiService
{
    Task<string> GenerateResponseAsync(string prompt, CancellationToken ct = default);
}
