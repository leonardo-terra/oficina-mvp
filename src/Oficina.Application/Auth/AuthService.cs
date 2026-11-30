using Oficina.Domain.Comum;

namespace Oficina.Application.Auth;

public sealed record TokenGerado(string Token, DateTimeOffset ExpiraEm);

public interface IUsuarioRepository
{
    Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken ct);
}

public interface IGeradorToken
{
    TokenGerado Gerar(Usuario usuario);
}

public interface IVerificadorSenha
{
    string Gerar(string senha);

    /// <summary>Com <paramref name="hash"/> nulo, gasta o mesmo tempo e devolve falso.</summary>
    bool Confere(string? hash, string senha);
}

public sealed class AuthService(IUsuarioRepository usuarios, IVerificadorSenha senhas, IGeradorToken tokens)
{
    public async Task<TokenGerado?> LoginAsync(string? email, string? senha, CancellationToken ct)
    {
        var normalizado = (email ?? "").Trim().ToLowerInvariant();

        // O PostgreSQL rejeita o caractere nulo; um e-mail assim não existe. A senha é conferida do mesmo
        // jeito, para a resposta levar o mesmo tempo.
        var usuario = normalizado.Any(char.IsControl)
            ? null
            : await usuarios.ObterPorEmailAsync(normalizado, ct);
        return senhas.Confere(usuario?.SenhaHash, senha ?? "") && usuario is not null
            ? tokens.Gerar(usuario)
            : null;
    }
}
