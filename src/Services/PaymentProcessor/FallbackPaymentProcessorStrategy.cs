using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using rinha_backend_2025.Configs;
using rinha_backend_2025.Dtos;
using rinha_backend_2025.Repositories.Models;

namespace rinha_backend_2025.Services.PaymentProcessor;

public class FallbackPaymentProcessorStrategy(
    IPaymentProcessorClient processorClient,
    IOptions<PaymentProcessorSettings> settings)
    : IPaymentProcessorStrategy
{
    private readonly string _processorUrl = settings.Value.FallbackUrl;

    public ProcessorType ProcessorType => ProcessorType.Fallback;

    public async Task<bool> ProcessAsync(PaymentProcessorRequest request, CancellationToken token)
    {
        return await processorClient.ProcessPaymentAsync(request, _processorUrl, token);
    }
} 