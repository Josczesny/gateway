using Gateway.Core.Enums;

namespace Gateway.Application.DTOs.Responses;

public sealed class PixCreateResponse
{
    public Guid TransactionId { get; set; }
    public TransactionStatus Status { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "BRL";
    public string Payload { get; set; } = string.Empty;
    public string QrCode { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
}
