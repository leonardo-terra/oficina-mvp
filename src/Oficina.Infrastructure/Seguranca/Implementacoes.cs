using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Oficina.Application.Auth;
using Oficina.Domain.Comum;

namespace Oficina.Infrastructure.Seguranca;

internal sealed class GeradorTokenJwt(OpcoesJwt opcoes, TimeProvider relogio) : IGeradorToken
{
    public TokenGerado Gerar(Usuario usuario)
    {
        var agora = relogio.GetUtcNow();
        var expiraEm = agora.AddMinutes(opcoes.ExpiracaoMinutos);
        var chave = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(opcoes.Chave));
        var token = new JwtSecurityToken(
            opcoes.Emissor,
            opcoes.Audiencia,
            [new Claim(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()), new Claim("role", "admin")],
            agora.UtcDateTime,
            expiraEm.UtcDateTime,
            new SigningCredentials(chave, SecurityAlgorithms.HmacSha256));

        return new TokenGerado(new JwtSecurityTokenHandler().WriteToken(token), expiraEm);
    }
}

internal sealed class VerificadorSenha : IVerificadorSenha
{
    private static readonly PasswordHasher<object> Hasher = new();
    private static readonly object Sujeito = new();
    private static readonly string HashDeComparacao = Hasher.HashPassword(Sujeito, Guid.NewGuid().ToString());

    public string Gerar(string senha) => Hasher.HashPassword(Sujeito, senha);

    public bool Confere(string? hash, string senha)
    {
        var resultado = Hasher.VerifyHashedPassword(Sujeito, hash ?? HashDeComparacao, senha);
        return hash is not null && resultado != PasswordVerificationResult.Failed;
    }
}
