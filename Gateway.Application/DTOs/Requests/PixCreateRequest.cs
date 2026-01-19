namespace Gateway.Application.DTOs.Requests;

public sealed class PixCreateRequest
{
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "BRL";
    public string? CustomerName { get; set; }
    public string? CustomerDocument { get; set; }
    public string? WebhookUrl { get; set; }
    public string? MerchantReference { get; set; }
}
