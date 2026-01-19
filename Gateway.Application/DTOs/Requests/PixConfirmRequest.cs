namespace Gateway.Application.DTOs.Requests;

public sealed class PixConfirmRequest
{
    public string? ProviderReference { get; set; }
    public string? WebhookUrl { get; set; }
}
