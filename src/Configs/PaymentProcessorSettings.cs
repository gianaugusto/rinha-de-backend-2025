public class PaymentProcessorSettings
{
    /// <summary>
    /// Primary payment processor URL.
    /// </summary>
    public string DefaultUrl { get; set; } = string.Empty;

    /// <summary>
    /// Backup payment processor URL if the default fails.
    /// </summary>
    public string FallbackUrl { get; set; } = string.Empty;

    /// <summary>
    /// Timeout for HTTP requests in milliseconds.
    /// </summary>
    public int HttpClientTimeoutMilliseconds { get; set; }

    /// <summary>
    /// Number of retry attempts for transient failures.
    /// </summary>
    public int RetryCount { get; set; }

    /// <summary>
    /// Base delay between retries (in milliseconds) and the max jitter to apply.
    /// </summary>
    public int RetryJitterMilliseconds { get; set; }
}
