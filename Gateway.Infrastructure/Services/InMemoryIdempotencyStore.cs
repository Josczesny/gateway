using System.Collections.Concurrent;
using Gateway.Application.Interfaces;
using Gateway.Application.Models;

namespace Gateway.Infrastructure.Services;

public sealed class InMemoryIdempotencyStore : IIdempotencyStore
{
    private readonly ConcurrentDictionary<string, IdempotencyRecord> _store = new();

    public Task<IdempotencyRecord?> GetAsync(string key, CancellationToken cancellationToken)
    {
        _store.TryGetValue(key, out var record);
        return Task.FromResult(record);
    }

    public Task StoreAsync(IdempotencyRecord record, CancellationToken cancellationToken)
    {
        _store[record.Key] = record;
        return Task.CompletedTask;
    }
}
