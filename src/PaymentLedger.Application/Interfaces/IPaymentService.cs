using PaymentLedger.Application.DTOs;
using PaymentLedger.Domain.Entities;

namespace PaymentLedger.Application.Interfaces;

public interface IPaymentService
{
    Task<Account> CreateAccountAsync(CreateAccountRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<Account>> GetAccountsAsync(CancellationToken ct = default);
    Task<TransferResult> TransferAsync(TransferRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<Transaction>> GetAccountTransactionsAsync(Guid accountId, CancellationToken ct = default);
}
