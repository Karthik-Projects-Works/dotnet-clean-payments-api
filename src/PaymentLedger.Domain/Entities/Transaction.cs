namespace PaymentLedger.Domain.Entities;

public enum TransactionStatus
{
    Completed = 1,
    Failed = 2
}

public class Transaction
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid SourceAccountId { get; set; }
    public Guid DestinationAccountId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "USD";
    public string Reference { get; set; } = string.Empty;
    public TransactionStatus Status { get; set; } = TransactionStatus.Completed;
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
