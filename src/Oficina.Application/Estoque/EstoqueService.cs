using Oficina.Application.Comum;
using Oficina.Domain.Comum;
using Oficina.Domain.Estoque;

namespace Oficina.Application.Estoque;

/// <param name="Codigo" example="FLT-001">Código único do item.</param>
/// <param name="Nome" example="Filtro de óleo">Nome.</param>
/// <param name="Tipo">Peca ou Insumo.</param>
/// <param name="Preco" example="35.50">Preço unitário.</param>
/// <param name="SaldoInicial" example="10">Saldo inicial (opcional).</param>
public sealed record ItemEstoqueRequest(
    string? Codigo, string? Nome, TipoItem? Tipo, decimal? Preco, int? SaldoInicial);

public sealed record AtualizarItemRequest(string? Nome, TipoItem? Tipo, decimal? Preco);

public sealed record EntradaRequest(int? Quantidade);

public sealed record AjusteRequest(int? NovoSaldo, string? Motivo);

public sealed record ItemEstoqueDto(Guid Id, string Codigo, string Nome, TipoItem Tipo, decimal Preco, int Saldo)
{
    public static ItemEstoqueDto De(ItemEstoque i) => new(i.Id, i.Codigo, i.Nome, i.Tipo, i.Preco.Valor, i.Saldo);
}

public sealed record MovimentacaoDto(
    TipoMovimentacao Tipo, int Quantidade, int SaldoResultante, Guid? OrdemServicoId, string? Motivo,
    DateTimeOffset OcorridaEm)
{
    public static MovimentacaoDto De(MovimentacaoEstoque m) =>
        new(m.Tipo, m.Quantidade, m.SaldoResultante, m.OrdemServicoId, m.Motivo, m.OcorridaEm);
}

public interface IItemEstoqueRepository
{
    Task<ItemEstoque?> ObterAsync(Guid id, CancellationToken ct);

    Task<IReadOnlyList<ItemEstoque>> ObterVariosAsync(IReadOnlyCollection<Guid> ids, CancellationToken ct);

    Task<bool> ExisteCodigoAsync(string codigo, CancellationToken ct);

    Task<bool> PossuiSaidaAsync(Guid itemId, CancellationToken ct);

    Task<Pagina<ItemEstoque>> ListarAsync(int pagina, int tamanho, CancellationToken ct);

    Task<Pagina<MovimentacaoEstoque>> ListarMovimentacoesAsync(
        Guid itemId, int pagina, int tamanho, CancellationToken ct);

    void Adicionar(ItemEstoque item);

    void Remover(ItemEstoque item);
}

public sealed class EstoqueService(IItemEstoqueRepository itens, IUnitOfWork uow, TimeProvider relogio)
{
    public async Task<ItemEstoqueDto> CriarAsync(ItemEstoqueRequest pedido, CancellationToken ct)
    {
        var item = ItemEstoque.Criar(
            pedido.Codigo!, pedido.Nome!, Exigir(pedido.Tipo, "Tipo"), Preco(pedido.Preco),
            pedido.SaldoInicial ?? 0, relogio.GetUtcNow());
        if (await itens.ExisteCodigoAsync(item.Codigo, ct))
            throw new ConflitoException("Já existe um item com este código.");

        itens.Adicionar(item);
        await uow.SalvarAsync(ct);
        return ItemEstoqueDto.De(item);
    }

    public async Task<ItemEstoqueDto> ObterAsync(Guid id, CancellationToken ct) =>
        ItemEstoqueDto.De(await CarregarAsync(id, ct));

    public async Task<Pagina<ItemEstoqueDto>> ListarAsync(int pagina, int tamanho, CancellationToken ct)
    {
        Paginacao.Validar(pagina, tamanho);
        return (await itens.ListarAsync(pagina, tamanho, ct)).Converter(ItemEstoqueDto.De);
    }

    public async Task<ItemEstoqueDto> AtualizarAsync(Guid id, AtualizarItemRequest pedido, CancellationToken ct)
    {
        var item = await CarregarAsync(id, ct);
        item.Atualizar(pedido.Nome!, Exigir(pedido.Tipo, "Tipo"), Preco(pedido.Preco));
        await uow.SalvarAsync(ct);
        return ItemEstoqueDto.De(item);
    }

    public Task<ItemEstoqueDto> RegistrarEntradaAsync(Guid id, EntradaRequest pedido, CancellationToken ct) =>
        MovimentarAsync(
            id, item => item.RegistrarEntrada(Exigir(pedido.Quantidade, "Quantidade"), relogio.GetUtcNow()), ct);

    public Task<ItemEstoqueDto> AjustarAsync(Guid id, AjusteRequest pedido, CancellationToken ct) =>
        MovimentarAsync(
            id, item => item.Ajustar(Exigir(pedido.NovoSaldo, "NovoSaldo"), pedido.Motivo!, relogio.GetUtcNow()), ct);

    public async Task<Pagina<MovimentacaoDto>> ListarMovimentacoesAsync(
        Guid id, int pagina, int tamanho, CancellationToken ct)
    {
        Paginacao.Validar(pagina, tamanho);
        await CarregarAsync(id, ct);
        return (await itens.ListarMovimentacoesAsync(id, pagina, tamanho, ct)).Converter(MovimentacaoDto.De);
    }

    public async Task ExcluirAsync(Guid id, CancellationToken ct)
    {
        var item = await CarregarAsync(id, ct);
        if (await itens.PossuiSaidaAsync(id, ct))
            throw new ConflitoException("O item já teve saída e não pode ser excluído.");

        itens.Remover(item);
        await uow.SalvarAsync(ct);
    }

    private async Task<ItemEstoqueDto> MovimentarAsync(Guid id, Action<ItemEstoque> operacao, CancellationToken ct)
    {
        var item = await CarregarAsync(id, ct);
        operacao(item);
        await uow.SalvarAsync(ct);
        return ItemEstoqueDto.De(item);
    }

    private static T Exigir<T>(T? valor, string campo)
        where T : struct =>
        valor ?? throw new DadoInvalidoException($"{campo} é obrigatório.");

    private static Dinheiro Preco(decimal? preco) => Dinheiro.De(Exigir(preco, "Preço"));

    private async Task<ItemEstoque> CarregarAsync(Guid id, CancellationToken ct) =>
        await itens.ObterAsync(id, ct) ?? throw new NaoEncontradoException("Item de estoque não encontrado.");
}
