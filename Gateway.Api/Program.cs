using Gateway.Api.Middleware;
using Gateway.Application.Interfaces;
using Gateway.Application.Services;
using Gateway.Infrastructure.Repositories;
using Gateway.Infrastructure.Services;
using Gateway.Infrastructure.Settings;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
builder.Services.Configure<CardVaultSettings>(builder.Configuration.GetSection("CardVault"));
builder.Services.AddSingleton(sp => sp.GetRequiredService<IOptions<CardVaultSettings>>().Value);
builder.Services.AddSingleton<ITransactionRepository, InMemoryTransactionRepository>();
builder.Services.AddSingleton<IIdempotencyStore, InMemoryIdempotencyStore>();
builder.Services.AddSingleton<ICardVault, InMemoryCardVault>();
builder.Services.AddSingleton<IAcquirerGateway, FakeAcquirerGateway>();
builder.Services.AddSingleton<IFraudService, FakeFraudService>();
builder.Services.AddSingleton<IPixProvider, DefaultPixProvider>();
builder.Services.AddSingleton<IWebhookPublisher, InMemoryWebhookPublisher>();
builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.AddScoped<TransactionService>();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseMiddleware<AuditLoggingMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();
