using Microsoft.EntityFrameworkCore;
using Oficina.Application.Auth;
using Oficina.Domain.Comum;
using Oficina.Infrastructure.Seguranca;

namespace Oficina.Infrastructure.Persistencia;

public sealed class SeedAdministrador(OficinaDbContext db, IVerificadorSenha senhas, OpcoesAdmin admin)
{
    /// <summary>Cria o administrador ou atualiza a senha quando a configuração muda.</summary>
    public async Task ExecutarAsync(CancellationToken ct = default)
    {
        var usuario = await db.Usuarios.SingleOrDefaultAsync(u => u.Email == admin.Email, ct);
        if (usuario is null)
            db.Usuarios.Add(new Usuario(admin.Email, senhas.Gerar(admin.Senha)));
        else if (!senhas.Confere(usuario.SenhaHash, admin.Senha))
            usuario.TrocarSenhaHash(senhas.Gerar(admin.Senha));

        await db.SaveChangesAsync(ct);
    }
}
