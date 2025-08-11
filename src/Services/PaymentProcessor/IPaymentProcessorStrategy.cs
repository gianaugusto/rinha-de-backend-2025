using System.Threading;
using System.Threading.Tasks;
using rinha_backend_2025.Dtos;
using rinha_backend_2025.Repositories.Models;

namespace rinha_backend_2025.Services.PaymentProcessor;

public interface IPaymentProcessorStrategy
{
    ProcessorType ProcessorType { get; }
    Task<bool> ProcessAsync(PaymentProcessorRequest request, CancellationToken token);
} 