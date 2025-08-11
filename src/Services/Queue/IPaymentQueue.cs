using System.Threading.Channels;
using System.Threading.Tasks;
using rinha_backend_2025.Dtos;

namespace rinha_backend_2025.Services.Queue;

public interface IPaymentQueue
{
    ValueTask EnqueueAsync(PaymentRequest paymentRequest);
    ChannelReader<PaymentRequest> Reader { get; }
}