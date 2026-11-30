using Oficina.Application.Comum;
using Oficina.Application.Estoque;
using Oficina.Domain.Estoque;

namespace Oficina.UnitTests.Falsos;

internal sealed class ItensEmMemoria : RepositorioEmMemoria<ItemEstoque>, IItemEstoqueRepository
{
    public Task<IReadOnlyList<ItemEstoque>> ObterVariosAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<ItemEstoque>>([.. Itens.Where(i => ids.Contains(i.Id))]);

    public Task<bool> ExisteCodigoAsync(string codigo, CancellationToken ct) =>
        Task.FromResult(Itens.Any(i => i.Codigo == codigo));

    public Task<bool> PossuiSaidaAsync(Guid itemId, CancellationToken ct) =>
        Task.FromResult(Itens.Any(i => i.Id == itemId && i.Movimentacoes.Any(m => m.Tipo == TipoMovimentacao.Saida)));

    public Task<Pagina<MovimentacaoEstoque>> ListarMovimentacoesAsync(
        Guid itemId, int pagina, int tamanho, CancellationToken ct)
    {
        var todas = Itens.Single(i => i.Id == itemId).Movimentacoes.ToList();
        return Task.FromResult(new Pagina<MovimentacaoEstoque>(
            [.. todas.Skip((pagina - 1) * tamanho).Take(tamanho)], pagina, tamanho, todas.Count));
    }
}
