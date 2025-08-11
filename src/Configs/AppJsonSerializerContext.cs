using System.Text.Json.Serialization;
using rinha_backend_2025.Dtos;
using rinha_backend_2025.Repositories.Models;

namespace rinha_backend_2025.Configs;

[JsonSerializable(typeof(PaymentRequest))]
[JsonSerializable(typeof(SummaryQueryResult))]
[JsonSerializable(typeof(PaymentSummaryResponse))]
[JsonSerializable(typeof(PaymentSummary))]
[JsonSerializable(typeof(PaymentProcessorRequest))]
[JsonSerializable(typeof(PaymentPurgeResponse))]
internal partial class AppJsonSerializerContext : JsonSerializerContext;