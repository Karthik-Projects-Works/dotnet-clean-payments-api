using Microsoft.EntityFrameworkCore;
using PaymentLedger.Domain.Entities;
using PaymentLedger.Domain.Interfaces;
using PaymentLedger.Infrastructure.Persistence;

namespace PaymentLedger.Infrastructure.Repositories;

public class AccountRepository : IAccountRepository
{
    private readonly AppDbContext _db;

    public AccountRepository(AppDbContext db) => _db = db;

    public Task<Account?> GetByIdAsync(Guid id, CancellationToken ct = default)
        => _db.Accounts.FirstOrDefaultAsync(a => a.Id == id, ct);

    public async Task<IReadOnlyList<Account>> GetAllAsync(CancellationToken ct = default)
        => await _db.Accounts.AsNoTracking().OrderBy(a => a.OwnerName).ToListAsync(ct);

    public async Task AddAsync(Account account, CancellationToken ct = default)
    {
        _db.Accounts.Add(account);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Account account, CancellationToken ct = default)
    {
        _db.Accounts.Update(account);
        await _db.SaveChangesAsync(ct);
    }
}
