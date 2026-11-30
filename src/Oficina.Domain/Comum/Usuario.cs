namespace Oficina.Domain.Comum;

/// <summary>Administrador da oficina.</summary>
public sealed class Usuario : Entidade
{
    private Usuario()
    {
    }

    public Usuario(string email, string senhaHash)
    {
        Email = email;
        SenhaHash = senhaHash;
    }

    public string Email { get; private set; } = "";

    public string SenhaHash { get; private set; } = "";

    public void TrocarSenhaHash(string senhaHash) => SenhaHash = senhaHash;
}
