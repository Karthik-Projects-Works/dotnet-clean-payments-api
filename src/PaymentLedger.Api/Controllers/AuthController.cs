using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using PaymentLedger.Application.DTOs;
using PaymentLedger.Application.Interfaces;

namespace PaymentLedger.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IJwtTokenGenerator _jwt;
    private readonly IConfiguration _config;

    public AuthController(IJwtTokenGenerator jwt, IConfiguration config)
    {
        _jwt = jwt;
        _config = config;
    }

    /// <summary>
    /// Issues a token for the single operator account supplied through configuration
    /// (Auth:Username / Auth:Password). Use ASP.NET Core Identity or an external IdP for multiple users.
    /// </summary>
    [HttpPost("token")]
    public ActionResult<AuthResponse> Token([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest("Username and password are required.");

        // Evaluate both comparisons so timing does not reveal which one failed.
        var userOk = SecureEquals(request.Username, _config["Auth:Username"]!);
        var passwordOk = SecureEquals(request.Password, _config["Auth:Password"]!);
        if (!(userOk & passwordOk))
            return Unauthorized("Invalid username or password.");

        var (token, expiresAt) = _jwt.GenerateToken(request.Username, "Operator");
        return Ok(new AuthResponse(token, expiresAt));
    }

    private static bool SecureEquals(string supplied, string expected) =>
        CryptographicOperations.FixedTimeEquals(
            SHA256.HashData(Encoding.UTF8.GetBytes(supplied)),
            SHA256.HashData(Encoding.UTF8.GetBytes(expected)));
}
