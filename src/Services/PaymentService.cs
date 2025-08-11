using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using rinha_backend_2025.Dtos;
using rinha_backend_2025.Repositories;
using rinha_backend_2025.Repositories.Models;
using rinha_backend_2025.Services.PaymentProcessor;
using rinha_backend_2025.Services.Queue;

namespace rinha_backend_2025.Services;

public class PaymentService(
    IEnumerable<IPaymentProcessorStrategy> processors,
    IPaymentRepository repository,
    IPaymentQueue queue,
    ILogger<PaymentService> logger)
{
    public async Task ProcessPaymentAsync(PaymentRequest paymentRequest, CancellationToken token)
{
    if (paymentRequest == null)
    {
        logger.LogError("Payment request is null");
        throw new ArgumentNullException(nameof(paymentRequest));
    }

    if (string.IsNullOrEmpty(paymentRequest.CorrelationId))
    {
        logger.LogError("CorrelationId is required");
        throw new ArgumentException("CorrelationId is required", nameof(paymentRequest.CorrelationId));
    }

    if (paymentRequest.Amount <= 0)
    {
        logger.LogError("Amount must be greater than zero");
        throw new ArgumentException("Amount must be greater than zero", nameof(paymentRequest.Amount));
    }

    var requestedAt = DateTime.UtcNow;
    var processorRequest = new PaymentProcessorRequest(
        paymentRequest.CorrelationId,
        paymentRequest.Amount,
        requestedAt);

    foreach (var processor in processors)
    {
        if (processor == null)
        {
            logger.LogWarning("Processor is null, skipping");
            continue;
        }

        try
        {
            if (!await processor.ProcessAsync(processorRequest, token))
            {
                logger.LogWarning("Processor {ProcessorType} failed to process payment", processor.ProcessorType);
                continue;
            }

            var payment = new Payment
            {
                CorrelationId = paymentRequest.CorrelationId,
                Amount = paymentRequest.Amount,
                RequestedAt = requestedAt,
                ProcessorType = processor.ProcessorType
            };

            await repository.SavePaymentAsync(payment, token);
            logger.LogInformation("Payment processed successfully using {ProcessorType}", processor.ProcessorType);
            return;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error processing payment with {ProcessorType}", processor.ProcessorType);
            continue;
        }
    }

    try
    {
        await queue.EnqueueAsync(paymentRequest);
        logger.LogInformation("Payment enqueued for later processing");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error enqueuing payment");
        throw;
    }
}
}
