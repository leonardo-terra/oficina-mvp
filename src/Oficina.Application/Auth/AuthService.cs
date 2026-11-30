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
        var usuario = await usuarios.ObterPorEmailAsync((email ?? "").Trim().ToLowerInvariant(), ct);
        return senhas.Confere(usuario?.SenhaHash, senha ?? "") && usuario is not null
            ? tokens.Gerar(usuario)
            : null;
    }
}
