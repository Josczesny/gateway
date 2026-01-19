using Gateway.Core.Enums;

namespace Gateway.Application.DTOs.Requests;

public sealed class AuthorizeCardRequest
{
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "BRL";

    public string CardNumber { get; set; } = string.Empty;
    public string CardHolderName { get; set; } = string.Empty;
    public int ExpMonth { get; set; }
    public int ExpYear { get; set; }
    public string Cvv { get; set; } = string.Empty;

    public CaptureMode CaptureMode { get; set; } = CaptureMode.Delayed;
    public decimal? CaptureAmount { get; set; }

    public string? Fingerprint { get; set; }
    public string? IpAddress { get; set; }
    public FraudDecision? FraudDecisionHint { get; set; }

    public string? WebhookUrl { get; set; }
    public string? MerchantReference { get; set; }
}
