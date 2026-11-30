using Oficina.Domain.Atendimento;
using Oficina.Domain.Comum;
using static Oficina.UnitTests.Atendimento.Cenarios;

namespace Oficina.UnitTests.Atendimento;

public class OrdemServicoOrcamentoTests
{
    [Fact]
    public void Orcamento_soma_servicos_e_pecas_e_agrupa_peca_repetida()
    {
        var os = NovaOsEmDiagnostico();
        var peca = Peca(35.50m, saldo: 10);
        os.AdicionarServico(Servico(120m), 1);
        os.AdicionarPeca(peca, 2);
        os.AdicionarPeca(peca, 1);

        var orcamento = os.GerarOrcamento(Agora);

        Assert.Equal(3, Assert.Single(os.Pecas).Quantidade);
        Assert.Equal(226.50m, orcamento.Total.Valor);
        Assert.Equal(2, orcamento.Linhas.Count);
        Assert.Equal(StatusOrdemServico.AguardandoAprovacao, os.Status);
        Assert.Equal(SituacaoOrcamento.Pendente, orcamento.Situacao);
    }

    [Fact]
    public void Preco_alterado_depois_nao_muda_o_orcamento()
    {
        var os = NovaOsEmDiagnostico();
        var servico = Servico(100m);
        os.AdicionarServico(servico, 1);
        var orcamento = os.GerarOrcamento(Agora);

        servico.Atualizar(servico.Nome, servico.Descricao, Dinheiro.De(999m));

        Assert.Equal(100m, orcamento.Total.Valor);
        Assert.Equal(100m, Assert.Single(orcamento.Linhas).PrecoUnitario.Valor);
    }

    [Fact]
    public void Item_repetido_mantem_o_preco_da_primeira_inclusao()
    {
        var os = NovaOs();
        var servico = Servico(100m);
        os.AdicionarServico(servico, 1);
        servico.Atualizar(servico.Nome, "", Dinheiro.De(500m));

        os.AdicionarServico(servico, 1);

        var linha = Assert.Single(os.Servicos);
        Assert.Equal(2, linha.Quantidade);
        Assert.Equal(100m, linha.PrecoUnitario.Valor);
    }

    [Fact]
    public void Orcamento_sem_itens_falha()
    {
        var os = NovaOsEmDiagnostico();

        Assert.Throws<RegraDeNegocioException>(() => os.GerarOrcamento(Agora));
        Assert.Empty(os.Orcamentos);
    }

    [Fact]
    public void Rejeitar_revisar_e_gerar_de_novo_preserva_o_orcamento_anterior()
    {
        var os = NovaOsEmDiagnostico();
        var servico = Servico(100m);
        var peca = Peca(50m, 5);
        os.AdicionarServico(servico, 1);
        os.AdicionarPeca(peca, 1);
        os.GerarOrcamento(Agora);
        os.RejeitarOrcamento("  Sem a peça  ", Agora);

        os.RemoverPeca(peca.Id);
        var novo = os.GerarOrcamento(Agora);

        Assert.Equal(2, novo.Numero);
        Assert.Same(novo, os.OrcamentoAtual);
        var primeiro = os.Orcamentos.Single(o => o.Numero == 1);
        Assert.Equal(150m, primeiro.Total.Valor);
        Assert.Equal(SituacaoOrcamento.Rejeitado, primeiro.Situacao);
        Assert.Equal("Sem a peça", primeiro.MotivoRejeicao);
        Assert.Equal(100m, novo.Total.Valor);
    }

    [Fact]
    public void Aprovacao_marca_o_orcamento_atual()
    {
        var os = OsEm(StatusOrdemServico.EmExecucao);

        Assert.Equal(SituacaoOrcamento.Aprovado, os.OrcamentoAtual!.Situacao);
        Assert.Equal(Agora, os.OrcamentoAtual.DecididoEm);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(1001)]
    [InlineData(int.MaxValue)]
    public void Quantidade_fora_da_faixa_e_rejeitada(int quantidade)
    {
        var os = NovaOs();

        Assert.Throws<DadoInvalidoException>(() => os.AdicionarServico(Servico(1m), quantidade));
        Assert.Throws<DadoInvalidoException>(() => os.AdicionarPeca(Peca(1m, 1), quantidade));
        Assert.Empty(os.Servicos);
        Assert.Empty(os.Pecas);
    }

    [Fact]
    public void Soma_de_linha_repetida_nao_passa_de_mil()
    {
        var os = NovaOs();
        var peca = Peca(1m, 1);
        os.AdicionarPeca(peca, 600);

        Assert.Throws<DadoInvalidoException>(() => os.AdicionarPeca(peca, 401));
        Assert.Equal(600, Assert.Single(os.Pecas).Quantidade);
    }

    [Theory]
    [InlineData(StatusOrdemServico.AguardandoAprovacao)]
    [InlineData(StatusOrdemServico.EmExecucao)]
    [InlineData(StatusOrdemServico.Finalizada)]
    [InlineData(StatusOrdemServico.Entregue)]
    public void Itens_so_mudam_em_recebida_ou_diagnostico(StatusOrdemServico status)
    {
        var os = OsEm(status);
        var servicoId = os.Servicos.Single().ServicoId;

        Assert.Throws<RegraDeNegocioException>(() => os.AdicionarServico(Servico(1m), 1));
        Assert.Throws<RegraDeNegocioException>(() => os.AdicionarPeca(Peca(1m, 1), 1));
        Assert.Throws<RegraDeNegocioException>(() => os.RemoverServico(servicoId));
    }

    [Fact]
    public void Remover_item_que_nao_esta_na_os_falha() =>
        Assert.Throws<RegraDeNegocioException>(() => NovaOs().RemoverPeca(Guid.NewGuid()));

    [Fact]
    public void Encerrar_sem_rejeicao_falha()
    {
        var os = NovaOsEmDiagnostico();

        Assert.Throws<RegraDeNegocioException>(() => os.EncerrarSemExecucao(Agora));
        Assert.Equal(StatusOrdemServico.EmDiagnostico, os.Status);
    }

    [Fact]
    public void Toda_mutacao_incrementa_a_revisao()
    {
        var os = NovaOs();
        var servico = Servico(10m);
        var anterior = os.Revisao;

        foreach (Action mutacao in new Action[]
                 {
                     () => os.AdicionarServico(servico, 1),
                     () => os.AdicionarServico(servico, 1),
                     () => os.RemoverServico(servico.Id),
                     () => os.IniciarDiagnostico(Agora),
                 })
        {
            mutacao();
            Assert.True(os.Revisao > anterior);
            anterior = os.Revisao;
        }
    }

    [Fact]
    public void Motivo_de_rejeicao_longo_demais_e_rejeitado_sem_mudar_a_os()
    {
        var os = OsEm(StatusOrdemServico.AguardandoAprovacao);

        Assert.Throws<DadoInvalidoException>(() => os.RejeitarOrcamento(new string('x', 501), Agora));
        Assert.Equal(StatusOrdemServico.AguardandoAprovacao, os.Status);
        Assert.Equal(SituacaoOrcamento.Pendente, os.OrcamentoAtual!.Situacao);
    }
}
