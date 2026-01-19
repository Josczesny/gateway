namespace Gateway.Application.Interfaces;

public interface IAcquirerGateway
{
    Task<bool> AuthorizeAsync(Guid transactionId, decimal amount, string currency, CancellationToken cancellationToken);
    Task<bool> CaptureAsync(Guid transactionId, decimal amount, string currency, CancellationToken cancellationToken);
}
