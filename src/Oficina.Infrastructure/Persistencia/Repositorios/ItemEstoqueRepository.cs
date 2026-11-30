using Microsoft.EntityFrameworkCore;
using Oficina.Application.Comum;
using Oficina.Application.Estoque;
using Oficina.Domain.Estoque;

namespace Oficina.Infrastructure.Persistencia.Repositorios;

internal sealed class ItemEstoqueRepository(OficinaDbContext db)
    : Repositorio<ItemEstoque>(db), IItemEstoqueRepository
{
    public async Task<IReadOnlyList<ItemEstoque>> ObterVariosAsync(
        IReadOnlyCollection<Guid> ids, CancellationToken ct) =>
        await Conjunto.Where(i => ids.Contains(i.Id)).ToListAsync(ct);

    public Task<bool> ExisteCodigoAsync(string codigo, CancellationToken ct) =>
        Conjunto.AnyAsync(i => i.Codigo == codigo, ct);

    public Task<bool> PossuiSaidaAsync(Guid itemId, CancellationToken ct) =>
        Db.Set<MovimentacaoEstoque>()
            .AnyAsync(m => m.ItemEstoqueId == itemId && m.Tipo == TipoMovimentacao.Saida, ct);

    public Task<Pagina<ItemEstoque>> ListarAsync(int pagina, int tamanho, CancellationToken ct) =>
        PaginarAsync(Conjunto.OrderBy(i => i.Nome).ThenBy(i => i.Id), pagina, tamanho, ct);

    public async Task<Pagina<MovimentacaoEstoque>> ListarMovimentacoesAsync(
        Guid itemId, int pagina, int tamanho, CancellationToken ct)
    {
        var consulta = Db.Set<MovimentacaoEstoque>().AsNoTracking().Where(m => m.ItemEstoqueId == itemId);
        var total = await consulta.CountAsync(ct);
        var itens = await consulta.OrderBy(m => m.OcorridaEm).ThenBy(m => m.Id)
            .Skip((pagina - 1) * tamanho).Take(tamanho).ToListAsync(ct);
        return new Pagina<MovimentacaoEstoque>(itens, pagina, tamanho, total);
    }
}
