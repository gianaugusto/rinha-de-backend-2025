using System;
using System.Threading;
using System.Threading.Tasks;
using rinha_backend_2025.Dtos;
using rinha_backend_2025.Repositories.Models;

namespace rinha_backend_2025.Repositories;

public interface IPaymentRepository
{
    Task SavePaymentAsync(Payment payment, CancellationToken token);
    Task<PaymentSummaryResponse> GetSummaryAsync(DateTime? start, DateTime? end, CancellationToken token);
    Task PurgePaymentsAsync(CancellationToken token);
} 