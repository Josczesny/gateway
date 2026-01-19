using Gateway.Core.Entities;

namespace Gateway.Application.Interfaces;

public interface IWebhookPublisher
{
    Task PublishAsync(Transaction transaction, string? webhookUrl, CancellationToken cancellationToken);
}
