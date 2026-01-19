namespace Gateway.Application.DTOs.Requests;

public sealed class CaptureRequest
{
    public decimal? Amount { get; set; }
    public string? MerchantReference { get; set; }
    public string? WebhookUrl { get; set; }
}
