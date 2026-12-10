using Microsoft.EntityFrameworkCore;
using PaymentLedger.Domain.Entities;

namespace PaymentLedger.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Transaction> Transactions => Set<Transaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.OwnerName).HasMaxLength(120).IsRequired();
            b.Property(x => x.AccountNumber).HasMaxLength(40).IsRequired();
            b.Property(x => x.Currency).HasMaxLength(10).IsRequired();
            b.Property(x => x.Balance).HasPrecision(18, 2);
        });

        modelBuilder.Entity<Transaction>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Amount).HasPrecision(18, 2);
            b.Property(x => x.Currency).HasMaxLength(10).IsRequired();
            b.Property(x => x.Reference).HasMaxLength(200);
        });
    }
}
