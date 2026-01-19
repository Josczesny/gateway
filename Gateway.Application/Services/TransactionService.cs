using Gateway.Application.DTOs.Requests;
using Gateway.Application.DTOs.Responses;
using Gateway.Application.Interfaces;
using Gateway.Core.Entities;
using Gateway.Core.Enums;
using Gateway.Core.ValueObjects;

namespace Gateway.Application.Services;

public sealed class TransactionService
{
    private readonly ITransactionRepository _transactions;
    private readonly ICardVault _cardVault;
    private readonly IAcquirerGateway _acquirer;
    private readonly IFraudService _fraudService;
    private readonly IPixProvider _pixProvider;
    private readonly IWebhookPublisher _webhookPublisher;
    private readonly IClock _clock;

    public TransactionService(
        ITransactionRepository transactions,
        ICardVault cardVault,
        IAcquirerGateway acquirer,
        IFraudService fraudService,
        IPixProvider pixProvider,
        IWebhookPublisher webhookPublisher,
        IClock clock)
    {
        _transactions = transactions;
        _cardVault = cardVault;
        _acquirer = acquirer;
        _fraudService = fraudService;
        _pixProvider = pixProvider;
        _webhookPublisher = webhookPublisher;
        _clock = clock;
    }

    public async Task<TransactionResponse> AuthorizeCardAsync(
        AuthorizeCardRequest request,
        CancellationToken cancellationToken)
    {
        ValidateAmount(request.Amount);

        var decision = await _fraudService.AnalyzeAsync(new FraudAnalysisRequest
        {
            Amount = request.Amount,
            Currency = request.Currency,
            Fingerprint = request.Fingerprint,
            IpAddress = request.IpAddress,
            DecisionHint = request.FraudDecisionHint
        }, cancellationToken);

        var transaction = new Transaction(
            Guid.NewGuid(),
            new Money(request.Amount, request.Currency),
            PaymentMethodType.Card,
            TransactionStatus.Denied,
            _clock.UtcNow);

        var tokenInfo = await _cardVault.TokenizeAsync(new CardData
        {
            CardNumber = request.CardNumber,
            CardHolderName = request.CardHolderName,
            ExpMonth = request.ExpMonth,
            ExpYear = request.ExpYear
        }, cancellationToken);

        transaction.AttachCard(new CardPaymentData(
            tokenInfo.Token,
            tokenInfo.Last4,
            tokenInfo.ExpMonth,
            tokenInfo.ExpYear));

        if (decision == FraudDecision.Reject || decision == FraudDecision.Review)
        {
            transaction.MarkDenied();
            await _transactions.AddAsync(transaction, cancellationToken);
            return Map(transaction);
        }

        var authorized = await _acquirer.AuthorizeAsync(
            transaction.Id,
            request.Amount,
            request.Currency,
            cancellationToken);

        if (authorized)
        {
            transaction.MarkAuthorized();
        }
        else
        {
            transaction.MarkDenied();
        }

        await _transactions.AddAsync(transaction, cancellationToken);

        if (authorized && request.CaptureMode == CaptureMode.Automatic)
        {
            var captureAmount = request.CaptureAmount ?? request.Amount;
            await CaptureInternalAsync(transaction, captureAmount, cancellationToken);
            await _transactions.UpdateAsync(transaction, cancellationToken);
        }

        await _webhookPublisher.PublishAsync(transaction, request.WebhookUrl, cancellationToken);

        return Map(transaction);
    }

    public async Task<TransactionResponse> CaptureAsync(
        Guid transactionId,
        CaptureRequest request,
        CancellationToken cancellationToken)
    {
        var transaction = await GetRequiredTransactionAsync(transactionId, cancellationToken);
        var captureAmount = request.Amount ?? transaction.Amount.Amount;
        await CaptureInternalAsync(transaction, captureAmount, cancellationToken);
        await _transactions.UpdateAsync(transaction, cancellationToken);
        await _webhookPublisher.PublishAsync(transaction, request.WebhookUrl, cancellationToken);
        return Map(transaction);
    }

    public async Task<TransactionResponse> VoidAsync(
        Guid transactionId,
        string? webhookUrl,
        CancellationToken cancellationToken)
    {
        var transaction = await GetRequiredTransactionAsync(transactionId, cancellationToken);
        if (transaction.Status != TransactionStatus.Authorized || transaction.CapturedAmount > 0)
        {
            throw new InvalidOperationException("Transacao nao pode ser cancelada.");
        }

        transaction.MarkVoided();
        await _transactions.UpdateAsync(transaction, cancellationToken);
        await _webhookPublisher.PublishAsync(transaction, webhookUrl, cancellationToken);
        return Map(transaction);
    }

    public async Task<TransactionResponse> RefundAsync(
        Guid transactionId,
        RefundRequest request,
        CancellationToken cancellationToken)
    {
        var transaction = await GetRequiredTransactionAsync(transactionId, cancellationToken);
        if (transaction.Status != TransactionStatus.Captured)
        {
            throw new InvalidOperationException("Transacao nao esta capturada.");
        }

        var refundable = transaction.CapturedAmount - transaction.RefundedAmount;
        var refundAmount = request.Amount ?? refundable;
        if (refundAmount <= 0 || refundAmount > refundable)
        {
            throw new InvalidOperationException("Valor de estorno invalido.");
        }

        var fullyRefunded = refundAmount >= refundable;
        transaction.MarkRefunded(refundAmount, fullyRefunded);

        await _transactions.UpdateAsync(transaction, cancellationToken);
        await _webhookPublisher.PublishAsync(transaction, request.WebhookUrl, cancellationToken);
        return Map(transaction);
    }

    public async Task<PixCreateResponse> CreatePixAsync(
        PixCreateRequest request,
        CancellationToken cancellationToken)
    {
        ValidateAmount(request.Amount);

        var transaction = new Transaction(
            Guid.NewGuid(),
            new Money(request.Amount, request.Currency),
            PaymentMethodType.Pix,
            TransactionStatus.Pending,
            _clock.UtcNow);

        var payload = await _pixProvider.CreateAsync(
            transaction.Id,
            request.Amount,
            request.Currency,
            cancellationToken);

        transaction.AttachPix(new PixPaymentData(payload.Payload, payload.QrCode));
        transaction.MarkPending();

        await _transactions.AddAsync(transaction, cancellationToken);

        return new PixCreateResponse
        {
            TransactionId = transaction.Id,
            Status = transaction.Status,
            Amount = transaction.Amount.Amount,
            Currency = transaction.Amount.Currency,
            Payload = payload.Payload,
            QrCode = payload.QrCode,
            CreatedAt = transaction.CreatedAt
        };
    }

    public async Task<TransactionResponse> ConfirmPixAsync(
        Guid transactionId,
        PixConfirmRequest request,
        CancellationToken cancellationToken)
    {
        var transaction = await GetRequiredTransactionAsync(transactionId, cancellationToken);
        if (transaction.Status != TransactionStatus.Pending)
        {
            throw new InvalidOperationException("Transacao Pix nao esta pendente.");
        }

        transaction.MarkPaid();
        await _transactions.UpdateAsync(transaction, cancellationToken);
        await _webhookPublisher.PublishAsync(transaction, request.WebhookUrl, cancellationToken);
        return Map(transaction);
    }

    private async Task<Transaction> GetRequiredTransactionAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        var transaction = await _transactions.GetAsync(id, cancellationToken);
        if (transaction is null)
        {
            throw new KeyNotFoundException("Transacao nao encontrada.");
        }

        return transaction;
    }

    private async Task CaptureInternalAsync(Transaction transaction, decimal amount, CancellationToken cancellationToken)
    {
        if (transaction.Status != TransactionStatus.Authorized &&
            transaction.Status != TransactionStatus.Captured)
        {
            throw new InvalidOperationException("Transacao nao autorizada para captura.");
        }

        var remaining = transaction.Amount.Amount - transaction.CapturedAmount;
        if (amount <= 0 || amount > remaining)
        {
            throw new InvalidOperationException("Valor de captura invalido.");
        }

        var captured = await _acquirer.CaptureAsync(
            transaction.Id,
            amount,
            transaction.Amount.Currency,
            cancellationToken);

        if (!captured)
        {
            throw new InvalidOperationException("Captura recusada pela adquirente.");
        }

        transaction.MarkCaptured(amount);
    }

    private static void ValidateAmount(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Valor deve ser maior que zero.");
        }
    }

    private static TransactionResponse Map(Transaction transaction)
    {
        return new TransactionResponse
        {
            TransactionId = transaction.Id,
            Status = transaction.Status,
            Amount = transaction.Amount.Amount,
            Currency = transaction.Amount.Currency,
            CapturedAmount = transaction.CapturedAmount,
            RefundedAmount = transaction.RefundedAmount,
            PaymentMethod = transaction.PaymentMethod,
            CardToken = transaction.Card?.CardToken,
            CardLast4 = transaction.Card?.Last4,
            CardExpMonth = transaction.Card?.ExpMonth,
            CardExpYear = transaction.Card?.ExpYear,
            CreatedAt = transaction.CreatedAt,
            UpdatedAt = transaction.UpdatedAt
        };
    }
}
