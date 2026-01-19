using Gateway.Core.Enums;

namespace Gateway.Application.DTOs.Responses;

public sealed class TransactionResponse
{
    public Guid TransactionId { get; set; }
    public TransactionStatus Status { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "BRL";
    public decimal CapturedAmount { get; set; }
    public decimal RefundedAmount { get; set; }
    public PaymentMethodType PaymentMethod { get; set; }
    public string? CardToken { get; set; }
    public string? CardLast4 { get; set; }
    public int? CardExpMonth { get; set; }
    public int? CardExpYear { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}
