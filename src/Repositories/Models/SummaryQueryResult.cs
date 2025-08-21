namespace rinha_backend_2025.Repositories.Models;

public class SummaryQueryResult
{
    public int DefaultTotalRequests { get; init; }
    public decimal DefaultTotalAmount { get; init; }
    public int FallbackTotalRequests { get; init; }
    public decimal FallbackTotalAmount { get; init; }
}