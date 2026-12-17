using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using PaymentLedger.Application.DTOs;

namespace PaymentLedger.UnitTests;

public class AuthTests : IDisposable
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public AuthTests()
    {
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(b =>
        {
            b.UseSetting("Jwt:Key", "test-only-signing-key-at-least-32-bytes");
            b.UseSetting("Auth:Username", "operator");
            b.UseSetting("Auth:Password", "correct-password");
        });
        _client = _factory.CreateClient();
    }

    [Theory]
    [InlineData("operator", "wrong-password")]
    [InlineData("someone-else", "correct-password")]
    [InlineData("anyone", "anything")]
    public async Task Token_IsRefused_ForInvalidCredentials(string username, string password)
    {
        var response = await _client.PostAsJsonAsync("/api/auth/token", new LoginRequest(username, password));
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Token_IsIssued_AndGrantsAccess_ForValidCredentials()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/token", new LoginRequest("operator", "correct-password"));
        response.EnsureSuccessStatusCode();
        var auth = await response.Content.ReadFromJsonAsync<AuthResponse>();

        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", auth!.AccessToken);
        var accounts = await _client.GetAsync("/api/payments/accounts");
        Assert.Equal(HttpStatusCode.OK, accounts.StatusCode);
    }

    [Fact]
    public async Task Payments_AreRefused_WithoutToken()
    {
        var response = await _client.GetAsync("/api/payments/accounts");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }
}
