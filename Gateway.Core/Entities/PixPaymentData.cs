namespace Gateway.Core.Entities;

public sealed class PixPaymentData
{
    public PixPaymentData(string payload, string qrCode)
    {
        Payload = payload;
        QrCode = qrCode;
    }

    public string Payload { get; }
    public string QrCode { get; }
}
