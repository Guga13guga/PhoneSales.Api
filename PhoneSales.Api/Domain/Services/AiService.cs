using Google.GenAI;
using Google.GenAI.Interactions.Models.Interactions;
using PhoneSales.Api.Domain.Dtos.Ai;
using PhoneSales.Api.Domain.Interfaces;

public class AiService(Client client, IConfiguration configuration) : IAiService
{
    private readonly string _model = configuration["GeminiModel"] ?? "gemini-3.5-flash-lite";
    private const string SystemPrompt = "You are a helpful phone sales assistant. Keep answers concise and focus on our inventory.";

    public async Task<AiResponse> GenerateResponseAsync(string prompt,string? systemPrompt, string? interactionId)
    {
        var interaction = (await client.Interactions.CreateAsync(new CreateModelInteraction
        {
            Model = _model,
            SystemInstruction = systemPrompt ?? SystemPrompt,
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