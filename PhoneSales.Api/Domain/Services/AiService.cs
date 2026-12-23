using Google.GenAI;
using Google.GenAI.Interactions.Models.Interactions;
using PhoneSales.Api.Domain.Dtos.Ai;
using PhoneSales.Api.Domain.Interfaces;

public class AiService(Client client, IConfiguration configuration) : IAiService
{
    private readonly string _model = configuration["GeminiModel"] ?? "gemini-3.5-flash-lite";

    public async Task<AiResponse> GenerateResponseAsync(string prompt, string? interactionId)
    {
        var interaction = (await client.Interactions.CreateAsync(new CreateModelInteraction
        {
            Model = _model, // Use the configured model here
            Input = InteractionsInput.CreateStr(prompt),
            PreviousInteractionId = interactionId
        })).Interaction!;

        return new AiResponse
        {
            Response = interaction.OutputText?.ToString(),
            InteractionIdForContinue = interaction.ContinuationIds?.FirstOrDefault()
        };
    }
}