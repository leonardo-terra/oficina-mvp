using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Oficina.Application.Auth;

namespace Oficina.Api.Controllers;

public sealed record LoginRequest(string? Email, string? Senha);

[ApiController]
[Route("api/auth")]
[Tags("Autenticação")]
[AllowAnonymous]
[EnableRateLimiting(Politicas.LimitePublico)]
public sealed class AuthController(AuthService auth) : ControllerBase
{
    /// <summary>Autentica o administrador e devolve um token JWT.</summary>
    [HttpPost("login")]
    [ProducesResponseType<TokenGerado>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Login(LoginRequest pedido, CancellationToken ct)
    {
        var token = await auth.LoginAsync(pedido.Email, pedido.Senha, ct);
        return token is null
            ? Problem(statusCode: StatusCodes.Status401Unauthorized, detail: "E-mail ou senha inválidos.")
            : Ok(token);
    }
}
