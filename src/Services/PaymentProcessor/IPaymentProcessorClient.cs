using System.Threading;
using System.Threading.Tasks;
using rinha_backend_2025.Dtos;

namespace rinha_backend_2025.Services.PaymentProcessor;

public interface IPaymentProcessorClient
{
    Task<bool> ProcessPaymentAsync(PaymentProcessorRequest request, string baseUrl, CancellationToken token);
} 