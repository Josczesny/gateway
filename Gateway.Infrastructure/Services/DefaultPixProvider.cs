using Gateway.Application.Interfaces;

namespace Gateway.Infrastructure.Services;

public sealed class DefaultPixProvider : IPixProvider
{
    public Task<PixPayload> CreateAsync(Guid transactionId, decimal amount, string currency, CancellationToken cancellationToken)
    {
        var payload = $"PIX|{transactionId:N}|{amount:0.00}|{currency}";
        var qrCode = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(payload));

        return Task.FromResult(new PixPayload
        {
            Payload = payload,
            QrCode = qrCode
        });
    }
}
