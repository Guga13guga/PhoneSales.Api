using Google.GenAI;
using Google.GenAI.Interactions.Models.Interactions;
using Microsoft.EntityFrameworkCore;
using PhoneSales.Api.Core.Database;
using PhoneSales.Api.Domain.Dtos.Ai;
using PhoneSales.Api.Domain.Interfaces;

public class AiService(Client client, IConfiguration configuration,PhoneSalesDbContext db) : IAiService
{
    private readonly string _model = configuration["GeminiModel"] ?? "gemini-3.5-flash-lite";
    private const string SystemPrompt = "You are a helpful phone sales assistant. Keep answers concise and focus on our inventory.";

    public async Task<AiResponse> GenerateResponseAsync(string prompt,string? systemPrompt, string? interactionId,bool? enableStreasming)
    {
        var allPhones = await db.PhoneModels.ToListAsync();
        systemPrompt ??= SystemPrompt;
        var jsonForAi = allPhones.Select(p => new
        {
            p.Id,
            p.Brand,
            p.Description,
            p.Price,
            p.Stock,
            p.StorageGb,
            p.Sku
        });

        systemPrompt += $"\n\nHere is the current inventory of phones:\n{System.Text.Json.JsonSerializer.Serialize(jsonForAi)}";

        var interaction = (await client.Interactions.CreateAsync(new CreateModelInteraction
        {
            Model = _model,
            SystemInstruction = systemPrompt ?? SystemPrompt,
            Input = InteractionsInput.CreateStr(prompt),
            PreviousInteractionId = interactionId,
            Stream = enableStreasming
        })).Interaction!;

        return new AiResponse
        {
            Response = interaction.OutputText?.ToString(),
            InteractionIdForContinue = interaction.ContinuationIds?.FirstOrDefault()
        };
    }
}