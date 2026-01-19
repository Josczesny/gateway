namespace Gateway.Application.DTOs.Requests;

public sealed class RefundRequest
{
    public decimal? Amount { get; set; }
    public string? Reason { get; set; }
    public string? MerchantReference { get; set; }
    public string? WebhookUrl { get; set; }
}
