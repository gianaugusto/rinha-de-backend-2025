namespace rinha_backend_2025.Dtos;

public record PaymentSummaryResponse(
    PaymentSummary Default,
    PaymentSummary Fallback
);

public record PaymentSummary(long TotalRequests, decimal TotalAmount);
