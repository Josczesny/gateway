using Gateway.Core.Enums;
using Gateway.Core.ValueObjects;

namespace Gateway.Core.Entities;

public sealed class Transaction
{
    public Transaction(
        Guid id,
        Money amount,
        PaymentMethodType paymentMethod,
        TransactionStatus status,
        DateTimeOffset createdAt)
    {
        Id = id;
        Amount = amount;
        PaymentMethod = paymentMethod;
        Status = status;
        CreatedAt = createdAt;
        UpdatedAt = createdAt;
        CapturedAmount = 0m;
        RefundedAmount = 0m;
    }

    public Guid Id { get; }
    public Money Amount { get; }
    public PaymentMethodType PaymentMethod { get; private set; }
    public TransactionStatus Status { get; private set; }
    public decimal CapturedAmount { get; private set; }
    public decimal RefundedAmount { get; private set; }
    public CardPaymentData? Card { get; private set; }
    public PixPaymentData? Pix { get; private set; }
    public DateTimeOffset CreatedAt { get; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public void AttachCard(CardPaymentData card)
    {
        Card = card;
        PaymentMethod = PaymentMethodType.Card;
        Touch();
    }

    public void AttachPix(PixPaymentData pix)
    {
        Pix = pix;
        PaymentMethod = PaymentMethodType.Pix;
        Touch();
    }

    public void MarkAuthorized()
    {
        Status = TransactionStatus.Authorized;
        Touch();
    }

    public void MarkDenied()
    {
        Status = TransactionStatus.Denied;
        Touch();
    }

    public void MarkCaptured(decimal amount)
    {
        CapturedAmount += amount;
        Status = TransactionStatus.Captured;
        Touch();
    }

    public void MarkVoided()
    {
        Status = TransactionStatus.Voided;
        Touch();
    }

    public void MarkRefunded(decimal amount, bool fullyRefunded)
    {
        RefundedAmount += amount;
        Status = fullyRefunded ? TransactionStatus.Refunded : TransactionStatus.Captured;
        Touch();
    }

    public void MarkPending()
    {
        Status = TransactionStatus.Pending;
        Touch();
    }

    public void MarkPaid()
    {
        Status = TransactionStatus.Paid;
        Touch();
    }

    private void Touch()
    {
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}
