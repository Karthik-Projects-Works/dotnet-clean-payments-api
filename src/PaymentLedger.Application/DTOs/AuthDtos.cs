namespace PaymentLedger.Application.DTOs;

public record LoginRequest(string Username, string Password);

public record AuthResponse(string AccessToken, DateTime ExpiresAtUtc);
