using PaymentLedger.Application.DTOs;
using PaymentLedger.Application.Interfaces;
using PaymentLedger.Domain.Entities;
using PaymentLedger.Domain.Interfaces;

namespace PaymentLedger.Application.Services;

public class PaymentService : IPaymentService
{
    private readonly IAccountRepository _accounts;
    private readonly ITransactionRepository _transactions;

    public PaymentService(IAccountRepository accounts, ITransactionRepository transactions)
    {
        _accounts = accounts;
        _transactions = transactions;
    }

    public async Task<Account> CreateAccountAsync(CreateAccountRequest request, CancellationToken ct = default)
    {
        if (request.InitialBalance < 0)
            throw new ArgumentException("Initial balance cannot be negative.", nameof(request));

        var account = new Account
        {
            OwnerName = request.OwnerName.Trim(),
            AccountNumber = request.AccountNumber.Trim(),
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "USD" : request.Currency.ToUpperInvariant(),
            Balance = request.InitialBalance
        };

        await _accounts.AddAsync(account, ct);
        return account;
    }

    public Task<IReadOnlyList<Account>> GetAccountsAsync(CancellationToken ct = default)
        => _accounts.GetAllAsync(ct);

    public async Task<TransferResult> TransferAsync(TransferRequest request, CancellationToken ct = default)
    {
        if (request.Amount <= 0)
            return new TransferResult(false, "Transfer amount must be greater than zero.");

        if (request.SourceAccountId == request.DestinationAccountId)
            return new TransferResult(false, "Source and destination accounts must differ.");

        var source = await _accounts.GetByIdAsync(request.SourceAccountId, ct);
        if (source is null)
            return new TransferResult(false, "Source account not found.");

        var destination = await _accounts.GetByIdAsync(request.DestinationAccountId, ct);
        if (destination is null)
            return new TransferResult(false, "Destination account not found.");

        if (!string.Equals(source.Currency, destination.Currency, StringComparison.OrdinalIgnoreCase))
            return new TransferResult(false, "Cross-currency transfers are not supported.");

        if (source.Balance < request.Amount)
            return new TransferResult(false, "Insufficient funds in source account.");

        source.Balance -= request.Amount;
        destination.Balance += request.Amount;

        var tx = new Transaction
        {
            SourceAccountId = source.Id,
            DestinationAccountId = destination.Id,
            Amount = request.Amount,
            Currency = source.Currency,
            Reference = request.Reference.Trim(),
            Status = TransactionStatus.Completed
        };

        await _accounts.UpdateAsync(source, ct);
        await _accounts.UpdateAsync(destination, ct);
        await _transactions.AddAsync(tx, ct);

        return new TransferResult(true, "Transfer completed.", tx.Id);
    }

    public Task<IReadOnlyList<Transaction>> GetAccountTransactionsAsync(Guid accountId, CancellationToken ct = default)
        => _transactions.GetByAccountIdAsync(accountId, ct);
}
