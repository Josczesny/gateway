namespace Gateway.Core.Entities;

public sealed class CardPaymentData
{
    public CardPaymentData(string cardToken, string last4, int expMonth, int expYear)
    {
        CardToken = cardToken;
        Last4 = last4;
        ExpMonth = expMonth;
        ExpYear = expYear;
    }

    public string CardToken { get; }
    public string Last4 { get; }
    public int ExpMonth { get; }
    public int ExpYear { get; }
}
