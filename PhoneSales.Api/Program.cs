using Google.GenAI;
using Microsoft.EntityFrameworkCore;
using PhoneSales.Api.Domain.Interfaces;
using PhoneSales.Api.Domain.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<IPhonesService, PhonesServices>();
builder.Services.AddScoped<IAttachmentsServices, AttachmentsServices>();
var geminiApiKey = Environment.GetEnvironmentVariable("GeminiApi")
    ?? throw new InvalidOperationException("GeminiApi is not configured.");

builder.Services.AddSingleton(new Client(apiKey: geminiApiKey));
builder.Services.AddScoped<IAiService, AiService>();
builder.Services.AddScoped<ISmtpService, SmtpService>();

if (builder.Environment.IsProduction())
{
    var connectionString = Environment.GetEnvironmentVariable("ConnectionString");
    builder.Services.AddDbContext<PhoneSales.Api.Core.Database.PhoneSalesDbContext>(options =>
    {
        options.UseNpgsql(connectionString);
    });
}
else
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
    builder.Services.AddDbContext<PhoneSales.Api.Core.Database.PhoneSalesDbContext>(options =>
    {
        options.UseNpgsql(connectionString);
    });
}

var app = builder.Build();



app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "PhoneSales.Api v1");
    c.RoutePrefix = string.Empty;
});

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
