using Gateway.Application.Models;

namespace Gateway.Application.Interfaces;

public interface IIdempotencyStore
{
    Task<IdempotencyRecord?> GetAsync(string key, CancellationToken cancellationToken);
    Task StoreAsync(IdempotencyRecord record, CancellationToken cancellationToken);
}
