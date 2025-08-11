using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using rinha_backend_2025.Configs;
using rinha_backend_2025.Dtos;
using rinha_backend_2025.Repositories.Models;

namespace rinha_backend_2025.Repositories;

public class PaymentRepository : IPaymentRepository
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<PaymentRepository> _logger;

    public PaymentRepository(ApplicationDbContext context, ILogger<PaymentRepository> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task SavePaymentAsync(Payment payment, CancellationToken token)
    {
        if (payment == null) throw new ArgumentNullException(nameof(payment));

        _context.Payments.Add(payment);
        await _context.SaveChangesAsync(token);
    }

    public async Task<PaymentSummaryResponse> GetSummaryAsync(DateTime? start, DateTime? end, CancellationToken token)
    {
        var startDate = start ?? DateTime.SpecifyKind(DateTime.MinValue, DateTimeKind.Utc);
        var endDate = end ?? DateTime.SpecifyKind(DateTime.MaxValue, DateTimeKind.Utc);

        var query = _context.Payments
            .Where(p => p.RequestedAt >= startDate && p.RequestedAt <= endDate);

        var defaultPayments = query.Where(p => p.ProcessorType == ProcessorType.Default);
        var fallbackPayments = query.Where(p => p.ProcessorType == ProcessorType.Fallback);

        var defaultTotalRequests = await defaultPayments.CountAsync(token);
        var defaultTotalAmount = await defaultPayments.SumAsync(p => p.Amount, token);
        var fallbackTotalRequests = await fallbackPayments.CountAsync(token);
        var fallbackTotalAmount = await fallbackPayments.SumAsync(p => p.Amount, token);

        return new PaymentSummaryResponse(
            new PaymentSummary(defaultTotalRequests, defaultTotalAmount),
            new PaymentSummary(fallbackTotalRequests, fallbackTotalAmount)
        );
    }

    public async Task PurgePaymentsAsync(CancellationToken token)
    {
        _context.Payments.ExecuteDelete();
        await _context.SaveChangesAsync(token);
    }
}
