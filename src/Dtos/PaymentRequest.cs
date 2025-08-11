using System;

namespace rinha_backend_2025.Dtos;

public record PaymentRequest (
    string CorrelationId,
    decimal Amount);
