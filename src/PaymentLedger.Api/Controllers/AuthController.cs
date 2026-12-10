using Microsoft.AspNetCore.Mvc;
using PaymentLedger.Application.DTOs;
using PaymentLedger.Application.Interfaces;

namespace PaymentLedger.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IJwtTokenGenerator _jwt;

    public AuthController(IJwtTokenGenerator jwt) => _jwt = jwt;

    /// <summary>
    /// Demo token endpoint for local/Swagger testing. Replace with ASP.NET Identity or external IdP in production.
    /// </summary>
    [HttpPost("token")]
    public ActionResult<AuthResponse> Token([FromBody] LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
            return BadRequest("Username and password are required.");

        var (token, expiresAt) = _jwt.GenerateToken(request.Username.Trim(), "Operator");
        return Ok(new AuthResponse(token, expiresAt));
    }
}
