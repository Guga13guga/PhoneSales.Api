using System.Runtime.CompilerServices;
using System.Text;
using Google.GenAI;
using Google.GenAI.Interactions.Models.Interactions;
using PhoneSales.Api.Domain.Interfaces;

namespace PhoneSales.Api.Domain.Services;

public class AiService(Client client, IConfiguration configuration) : IAiService
{
    private readonly string _model = configuration["GeminiModel"] ?? "gemini-3.8-flash";

    public async IAsyncEnumerable<string> StreamResponseAsync(
        string prompt,
        [EnumeratorCancellation] CancellationToken ct = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(prompt);
        ct.ThrowIfCancellationRequested();

        var response = await client.Interactions.CreateAsync(new CreateModelInteraction
        {
            Model = _model,
            Input = InteractionsInput.CreateStr(prompt),
            Stream = true,
        });

        var events = response.InteractionSSEStreamEvent
            ?? throw new InvalidOperationException("Gemini returned no response stream.");

        await foreach (var sseEvent in events.WithCancellation(ct))
        {
            var text = sseEvent.GetDataStepDelta()?.GetDeltaText()?.Text;
            if (!string.IsNullOrEmpty(text))
            {
                yield return text;
            }
        }
    }

    public async Task<string> GenerateResponseAsync(string prompt, CancellationToken ct = default)
    {
        var result = new StringBuilder();

        await foreach (var chunk in StreamResponseAsync(prompt, ct))
        {
            result.Append(chunk);
        }

        return result.ToString();
    }
}