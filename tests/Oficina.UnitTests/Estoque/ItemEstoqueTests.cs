using Oficina.Domain.Comum;
using Oficina.Domain.Estoque;

namespace Oficina.UnitTests.Estoque;

public class ItemEstoqueTests
{
    private static readonly DateTimeOffset Agora = new(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Baixa_reduz_saldo_e_registra_movimentacao()
    {
        var item = Item(saldo: 5);
        var os = Guid.NewGuid();

        item.Baixar(2, os, Agora);

        Assert.Equal(3, item.Saldo);
        var movimento = item.Movimentacoes.Last();
        Assert.Equal(TipoMovimentacao.Saida, movimento.Tipo);
        Assert.Equal(3, movimento.SaldoResultante);
        Assert.Equal(os, movimento.OrdemServicoId);
        var evento = Assert.IsType<EstoqueBaixado>(item.Eventos.Last());
        Assert.Equal(2, evento.Quantidade);
    }

    [Fact]
    public void Baixa_acima_do_saldo_falha_sem_alterar_nada()
    {
        var item = Item(saldo: 1);
        var antes = item.Movimentacoes.Count;

        Assert.Throws<RegraDeNegocioException>(() => item.Baixar(2, Guid.NewGuid(), Agora));

        Assert.Equal(1, item.Saldo);
        Assert.Equal(antes, item.Movimentacoes.Count);
        Assert.Empty(item.Eventos);
    }

    [Fact]
    public void Entrada_soma_ao_saldo_e_gera_evento()
    {
        var item = Item(saldo: 0);
        Assert.Empty(item.Movimentacoes);

        item.RegistrarEntrada(4, Agora);

        Assert.Equal(4, item.Saldo);
        Assert.Equal(TipoMovimentacao.Entrada, Assert.Single(item.Movimentacoes).Tipo);
        Assert.IsType<EstoqueEntradaRegistrada>(Assert.Single(item.Eventos));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(1001)]
    [InlineData(int.MinValue)]
    public void Rejeita_quantidade_fora_da_faixa(int quantidade)
    {
        var item = Item(saldo: 5);

        Assert.Throws<DadoInvalidoException>(() => item.RegistrarEntrada(quantidade, Agora));
        Assert.Throws<DadoInvalidoException>(() => item.Baixar(quantidade, Guid.NewGuid(), Agora));
        Assert.Equal(5, item.Saldo);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1_000_001)]
    public void Rejeita_saldo_inicial_ou_ajuste_fora_da_faixa(int saldo)
    {
        Assert.Throws<DadoInvalidoException>(() => Item(saldo));
        Assert.Throws<DadoInvalidoException>(() => Item(1).Ajustar(saldo, "inventário", Agora));
    }

    [Fact]
    public void Entrada_nao_ultrapassa_o_saldo_maximo() =>
        Assert.Throws<DadoInvalidoException>(() => Item(1_000_000).RegistrarEntrada(1, Agora));

    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    public void Ajuste_exige_motivo(string? motivo) =>
        Assert.Throws<DadoInvalidoException>(() => Item(5).Ajustar(3, motivo!, Agora));

    [Fact]
    public void Ajuste_define_o_saldo_e_guarda_o_motivo()
    {
        var item = Item(saldo: 5);

        item.Ajustar(2, "Contagem física", Agora);

        Assert.Equal(2, item.Saldo);
        var movimento = item.Movimentacoes.Last();
        Assert.Equal(TipoMovimentacao.Ajuste, movimento.Tipo);
        Assert.Equal(3, movimento.Quantidade);
        Assert.Equal("Contagem física", movimento.Motivo);
        Assert.IsType<EstoqueAjustado>(item.Eventos.Last());
    }

    [Fact]
    public void Codigo_e_normalizado_e_atualizar_nao_muda_saldo_nem_codigo()
    {
        var item = Item(saldo: 5);

        item.Atualizar("Filtro novo", TipoItem.Insumo, Dinheiro.De(40));

        Assert.Equal("FLT-01", item.Codigo);
        Assert.Equal(5, item.Saldo);
        Assert.Equal(TipoItem.Insumo, item.Tipo);
    }

    [Fact]
    public void Rejeita_tipo_desconhecido() =>
        Assert.Throws<DadoInvalidoException>(() => Item(1).Atualizar("x", (TipoItem)9, Dinheiro.Zero));

    private static ItemEstoque Item(int saldo) =>
        ItemEstoque.Criar(" flt-01 ", "Filtro de óleo", TipoItem.Peca, Dinheiro.De(35m), saldo, Agora);
}
