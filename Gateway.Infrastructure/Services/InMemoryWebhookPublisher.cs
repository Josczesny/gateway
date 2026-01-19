using Gateway.Application.Interfaces;
using Gateway.Core.Entities;
using Microsoft.Extensions.Logging;

namespace Gateway.Infrastructure.Services;

public sealed class InMemoryWebhookPublisher : IWebhookPublisher
{
    private readonly ILogger<InMemoryWebhookPublisher> _logger;

    public InMemoryWebhookPublisher(ILogger<InMemoryWebhookPublisher> logger)
    {
        _logger = logger;
    }

    public Task PublishAsync(Transaction transaction, string? webhookUrl, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(webhookUrl))
        {
            return Task.CompletedTask;
        }

        _logger.LogInformation(
            "Webhook publish: transactionId={TransactionId} status={Status} target={WebhookUrl}",
            transaction.Id,
            transaction.Status,
            webhookUrl);

        return Task.CompletedTask;
    }
}
