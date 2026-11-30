using Microsoft.EntityFrameworkCore;
using Oficina.Application.Catalogo;
using Oficina.Application.Comum;
using Oficina.Domain.Catalogo;

namespace Oficina.Infrastructure.Persistencia.Repositorios;

internal sealed class ServicoCatalogoRepository(OficinaDbContext db)
    : Repositorio<ServicoCatalogo>(db), IServicoCatalogoRepository
{
    public Task<bool> ExisteNomeAsync(string nome, Guid? exceto, CancellationToken ct)
    {
#pragma warning disable CA1862, CA1304, CA1311 // Traduzido para lower() no SQL.
        var procurado = nome.ToLower();
        return Conjunto.AnyAsync(s => s.Id != exceto && s.Nome.ToLower() == procurado, ct);
#pragma warning restore CA1862, CA1304, CA1311
    }

    public Task<Pagina<ServicoCatalogo>> ListarAsync(int pagina, int tamanho, CancellationToken ct) =>
        PaginarAsync(Conjunto.OrderBy(s => s.Nome).ThenBy(s => s.Id), pagina, tamanho, ct);
}
