using Microsoft.EntityFrameworkCore;
using Oficina.Application.Comum;
using Oficina.Domain.Comum;

namespace Oficina.Infrastructure.Persistencia.Repositorios;

internal abstract class Repositorio<T>(OficinaDbContext db)
    where T : AgregadoRaiz
{
    protected OficinaDbContext Db => db;

    protected DbSet<T> Conjunto => db.Set<T>();

    public virtual Task<T?> ObterAsync(Guid id, CancellationToken ct) =>
        Conjunto.SingleOrDefaultAsync(e => e.Id == id, ct);

    public void Adicionar(T entidade) => Conjunto.Add(entidade);

    public void Remover(T entidade) => Conjunto.Remove(entidade);

    protected static async Task<Pagina<T>> PaginarAsync(
        IQueryable<T> consulta, int pagina, int tamanho, CancellationToken ct)
    {
        var total = await consulta.CountAsync(ct);
        var itens = await consulta.Skip((pagina - 1) * tamanho).Take(tamanho).AsNoTracking().ToListAsync(ct);
        return new Pagina<T>(itens, pagina, tamanho, total);
    }
}
