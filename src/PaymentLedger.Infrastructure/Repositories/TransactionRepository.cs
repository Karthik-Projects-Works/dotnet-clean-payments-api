using Microsoft.EntityFrameworkCore;
using PaymentLedger.Domain.Entities;
using PaymentLedger.Domain.Interfaces;
using PaymentLedger.Infrastructure.Persistence;

namespace PaymentLedger.Infrastructure.Repositories;

public class TransactionRepository : ITransactionRepository
{
    private readonly AppDbContext _db;

    public TransactionRepository(AppDbContext db) => _db = db;

    public async Task AddAsync(Transaction transaction, CancellationToken ct = default)
    {
        _db.Transactions.Add(transaction);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<Transaction>> GetByAccountIdAsync(Guid accountId, CancellationToken ct = default)
        => await _db.Transactions.AsNoTracking()
            .Where(t => t.SourceAccountId == accountId || t.DestinationAccountId == accountId)
            .OrderByDescending(t => t.CreatedAtUtc)
            .ToListAsync(ct);
}
