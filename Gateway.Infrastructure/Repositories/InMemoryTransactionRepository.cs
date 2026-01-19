using System.Collections.Concurrent;
using Gateway.Application.Interfaces;
using Gateway.Core.Entities;

namespace Gateway.Infrastructure.Repositories;

public sealed class InMemoryTransactionRepository : ITransactionRepository
{
    private readonly ConcurrentDictionary<Guid, Transaction> _store = new();

    public Task<Transaction?> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        _store.TryGetValue(id, out var transaction);
        return Task.FromResult(transaction);
    }

    public Task AddAsync(Transaction transaction, CancellationToken cancellationToken)
    {
        if (!_store.TryAdd(transaction.Id, transaction))
        {
            throw new InvalidOperationException("Transacao ja existe.");
        }

        return Task.CompletedTask;
    }

    public Task UpdateAsync(Transaction transaction, CancellationToken cancellationToken)
    {
        _store[transaction.Id] = transaction;
        return Task.CompletedTask;
    }
}
