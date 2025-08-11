using System;

namespace rinha_backend_2025.Dtos;

public record PaymentProcessorRequest(
    string CorrelationId,
    decimal Amount,
    DateTime RequestedAt
);
