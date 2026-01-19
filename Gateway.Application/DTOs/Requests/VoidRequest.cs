namespace Gateway.Application.DTOs.Requests;

public sealed class VoidRequest
{
    public string? WebhookUrl { get; set; }
    public string? MerchantReference { get; set; }
}
