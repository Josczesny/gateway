namespace Gateway.Application.Interfaces;

public interface IPixProvider
{
    Task<PixPayload> CreateAsync(Guid transactionId, decimal amount, string currency, CancellationToken cancellationToken);
}

public sealed class PixPayload
{
    public required string Payload { get; init; }
    public required string QrCode { get; init; }
}
