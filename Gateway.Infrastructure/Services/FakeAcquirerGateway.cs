using Gateway.Application.Interfaces;

namespace Gateway.Infrastructure.Services;

public sealed class FakeAcquirerGateway : IAcquirerGateway
{
    public Task<bool> AuthorizeAsync(Guid transactionId, decimal amount, string currency, CancellationToken cancellationToken)
    {
        return Task.FromResult(true);
    }

    public Task<bool> CaptureAsync(Guid transactionId, decimal amount, string currency, CancellationToken cancellationToken)
    {
        return Task.FromResult(true);
    }
}
