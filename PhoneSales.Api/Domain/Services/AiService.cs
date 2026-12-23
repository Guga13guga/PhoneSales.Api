using Google.GenAI;
using Google.GenAI.Interactions.Models.Interactions;
using PhoneSales.Api.Domain.Interfaces;

namespace PhoneSales.Api.Domain.Services;

public class AiService: IAiService
{
    private readonly IConfiguration _configuration;

    public AiService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<TextDelta?> GenerateResponseAsync(string prompt)
    {
        var apiKey = Environment.GetEnvironmentVariable("GeminiApi");
        var client = new Client(apiKey: apiKey);

        var response = await client.Interactions.CreateAsync(new CreateModelInteraction
        {
            Model = "gemini-helium",
            Input = InteractionsInput.CreateStr(prompt),
            Stream = true,
        });

        if (response.InteractionSSEStreamEvent != null)
        {
            await foreach (var sseEvent in response.InteractionSSEStreamEvent)
            {
                var textDelta = sseEvent.GetDataStepDelta()?.GetDeltaText();
                if (textDelta != null)
                {
                    return textDelta;
                }
            }
        }
        return null;
    }
}
