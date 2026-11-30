using Microsoft.EntityFrameworkCore;
using Oficina.Application.Auth;
using Oficina.Domain.Comum;

namespace Oficina.Infrastructure.Persistencia.Repositorios;

internal sealed class UsuarioRepository(OficinaDbContext db) : IUsuarioRepository
{
    public Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken ct) =>
        db.Usuarios.SingleOrDefaultAsync(u => u.Email == email, ct);
}
