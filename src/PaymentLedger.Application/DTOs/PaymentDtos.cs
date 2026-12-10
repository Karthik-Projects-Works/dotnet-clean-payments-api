namespace PaymentLedger.Application.DTOs;

public record CreateAccountRequest(string OwnerName, string AccountNumber, string Currency, decimal InitialBalance);

public record TransferRequest(Guid SourceAccountId, Guid DestinationAccountId, decimal Amount, string Reference);

public record TransferResult(bool Success, string Message, Guid? TransactionId = null);
