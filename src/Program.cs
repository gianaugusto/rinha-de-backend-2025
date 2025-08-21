using System;
using System.Text.Json;
using System.Threading;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using Polly.Extensions.Http;
using rinha_backend_2025.Configs;
using rinha_backend_2025.Dtos;
using rinha_backend_2025.Repositories;
using rinha_backend_2025.Services;
using rinha_backend_2025.Services.PaymentProcessor;
using rinha_backend_2025.Services.Queue;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.AddSingleton<IPaymentQueue, PaymentQueue>();
builder.Services.AddSingleton<IPaymentProcessorClient, HttpPaymentProcessorClient>();
builder.Services.AddSingleton<IPaymentProcessorStrategy, DefaultPaymentProcessorStrategy>();
builder.Services.AddSingleton<IPaymentProcessorStrategy, FallbackPaymentProcessorStrategy>();
builder.Services.AddSingleton<PaymentService>();
builder.Services.AddHostedService<PaymentWorker>();

// Add HttpClient Configuration
builder.Services.AddHttpClient("PaymentProcessor", (serviceProvider, client) =>
{
    var settings = serviceProvider.GetRequiredService<IOptions<PaymentProcessorSettings>>().Value;
    client.Timeout = TimeSpan.FromMilliseconds(settings.HttpClientTimeoutMilliseconds);
})
.AddPolicyHandler((serviceProvider, _) =>
{
    var settings = serviceProvider.GetRequiredService<IOptions<PaymentProcessorSettings>>().Value;

    var retryPolicy = HttpPolicyExtensions
        .HandleTransientHttpError()
        .OrResult(msg => !msg.IsSuccessStatusCode)
        .WaitAndRetryAsync(
            settings.RetryCount,
            _ =>
                TimeSpan.FromMilliseconds(settings.RetryJitterMilliseconds) +
                TimeSpan.FromMilliseconds(new Random().Next(0, settings.RetryJitterMilliseconds)));

    return retryPolicy;
});

// Configure Entity Framework
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    var connectionString = builder.Configuration["ConnectionStrings:Postgres"];
    options.UseNpgsql(connectionString);
});

// Register the repository with Entity Framework
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();

// Add memory cache
builder.Services.AddMemoryCache();

// Register the serializer options
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonSerializerContext.Default);
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
});

builder.Logging.ClearProviders();
builder.Services.AddLogging(configure => configure.AddConsole());
builder.Services.AddLogging(configure => configure.AddDebug());
builder.Logging.SetMinimumLevel(LogLevel.Information);

if (builder.Environment.IsProduction())
{
    builder.Logging.SetMinimumLevel(LogLevel.Error);
}

var app = builder.Build();

app.MapPost("/payments", async (
    [FromBody] PaymentRequest request,
    [FromServices] IPaymentQueue queue,
    [FromServices] PaymentService paymentService,
    CancellationToken token) =>
{
    await paymentService.ProcessPaymentAsync(request, token);
    return Results.Accepted();
});

app.MapGet("/payments-summary", async (
    [FromQuery] DateTime? from,
    [FromQuery] DateTime? to,
    [FromServices] IPaymentRepository repository,
    CancellationToken token) =>
{
    var response = await repository.GetSummaryAsync(from, to, token);
    return Results.Ok(response);
});

app.MapPost("/purge-payments", async (
    [FromServices] IPaymentRepository repository,
    CancellationToken token) =>
{
    await repository.PurgePaymentsAsync(token);
    return Results.Ok(new PaymentPurgeResponse("All payments purged permanently."));
});

app.Run();
