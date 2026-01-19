namespace Gateway.Infrastructure.Settings;

public sealed class CardVaultSettings
{
    public string EncryptionKeyBase64 { get; set; } = string.Empty;
    public string EncryptionIvBase64 { get; set; } = string.Empty;
}
