namespace Gateway.Core.Enums;

public enum TransactionStatus
{
    Authorized = 1,
    Denied = 2,
    Captured = 3,
    Voided = 4,
    Refunded = 5,
    Pending = 6,
    Paid = 7
}
