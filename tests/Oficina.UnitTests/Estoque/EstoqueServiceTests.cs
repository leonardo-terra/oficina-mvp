using Oficina.Application.Comum;
using Oficina.Application.Estoque;
using Oficina.Domain.Comum;
using Oficina.Domain.Estoque;
using Oficina.UnitTests.Falsos;

namespace Oficina.UnitTests.Estoque;

public class EstoqueServiceTests
{
    private readonly ItensEmMemoria _itens = new();
    private readonly UnitOfWorkFalso _uow = new();

    private EstoqueService Servico => new(_itens, _uow, TimeProvider.System);

    [Fact]
    public async Task Saldo_inicial_ausente_vale_zero_e_codigo_duplicado_gera_conflito()
    {
        var criado = await Servico.CriarAsync(Pedido("FLT-01"), default);

        Assert.Equal(0, criado.Saldo);
        await Assert.ThrowsAsync<ConflitoException>(() => Servico.CriarAsync(Pedido(" flt-01 "), default));
    }

    [Fact]
    public async Task Entrada_e_ajuste_atualizam_o_saldo()
    {
        var item = await Servico.CriarAsync(Pedido("OLE-01"), default);

        Assert.Equal(7, (await Servico.RegistrarEntradaAsync(item.Id, new(7), default)).Saldo);
        Assert.Equal(2, (await Servico.AjustarAsync(item.Id, new(2, "inventário"), default)).Saldo);
        var historico = await Servico.ListarMovimentacoesAsync(item.Id, 1, 20, default);
        Assert.Equal(2, historico.Total);
    }

    [Fact]
    public async Task Campos_obrigatorios_ausentes_geram_dado_invalido()
    {
        var item = await Servico.CriarAsync(Pedido("OLE-02"), default);

        await Assert.ThrowsAsync<DadoInvalidoException>(
            () => Servico.CriarAsync(new("X-1", "x", null, 1m, 0), default));
        await Assert.ThrowsAsync<DadoInvalidoException>(
            () => Servico.CriarAsync(new("X-2", "x", TipoItem.Peca, null, 0), default));
        await Assert.ThrowsAsync<DadoInvalidoException>(
            () => Servico.RegistrarEntradaAsync(item.Id, new(null), default));
        await Assert.ThrowsAsync<DadoInvalidoException>(
            () => Servico.AjustarAsync(item.Id, new(null, "x"), default));
    }

    [Fact]
    public async Task Nao_exclui_item_com_saida_registrada()
    {
        var criado = await Servico.CriarAsync(Pedido("OLE-03", saldo: 5), default);
        _itens.Itens.Single().Baixar(1, Guid.NewGuid(), DateTimeOffset.UtcNow);

        await Assert.ThrowsAsync<ConflitoException>(() => Servico.ExcluirAsync(criado.Id, default));
        Assert.Single(_itens.Itens);
    }

    [Fact]
    public async Task Item_inexistente_gera_nao_encontrado()
    {
        await Assert.ThrowsAsync<NaoEncontradoException>(() => Servico.ObterAsync(Guid.NewGuid(), default));
        await Assert.ThrowsAsync<NaoEncontradoException>(
            () => Servico.ListarMovimentacoesAsync(Guid.NewGuid(), 1, 20, default));
    }

    private static ItemEstoqueRequest Pedido(string codigo, int? saldo = null) =>
        new(codigo, "Filtro", TipoItem.Peca, 35m, saldo);
}
