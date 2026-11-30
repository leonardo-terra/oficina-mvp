using Oficina.Domain.Atendimento;
using Oficina.Domain.Comum;
using static Oficina.UnitTests.Atendimento.Cenarios;
using S = Oficina.Domain.Atendimento.StatusOrdemServico;

namespace Oficina.UnitTests.Atendimento;

public class OrdemServicoTransicoesTests
{
    private static readonly Dictionary<string, Action<OrdemServico>> Acoes = new()
    {
        ["IniciarDiagnostico"] = os => os.IniciarDiagnostico(Agora),
        ["GerarOrcamento"] = os => os.GerarOrcamento(Agora),
        ["AprovarOrcamento"] = os => os.AprovarOrcamento(Agora),
        ["RejeitarOrcamento"] = os => os.RejeitarOrcamento(null, Agora),
        ["EncerrarSemExecucao"] = os => os.EncerrarSemExecucao(Agora),
        ["Finalizar"] = os => os.Finalizar(Agora),
        ["RegistrarEntrega"] = os => os.RegistrarEntrega(Agora),
    };

    // EncerrarSemExecucao fica fora: depende de rejeição e tem testes próprios.
    private static readonly HashSet<(S, string)> Permitidas =
    [
        (S.Recebida, "IniciarDiagnostico"),
        (S.EmDiagnostico, "GerarOrcamento"),
        (S.AguardandoAprovacao, "AprovarOrcamento"),
        (S.AguardandoAprovacao, "RejeitarOrcamento"),
        (S.EmExecucao, "Finalizar"),
        (S.Finalizada, "RegistrarEntrega"),
    ];

    public static TheoryData<S, string> Proibidas()
    {
        var dados = new TheoryData<S, string>();
        foreach (var status in Enum.GetValues<S>())
        {
            foreach (var acao in Acoes.Keys.Where(a => !Permitidas.Contains((status, a))))
                dados.Add(status, acao);
        }

        return dados;
    }

    [Theory]
    [MemberData(nameof(Proibidas))]
    public void Transicao_proibida_falha_sem_alterar_nada(S status, string acao)
    {
        var os = OsEm(status);
        var historico = os.Historico.Count;
        var revisao = os.Revisao;
        os.LimparEventos();

        Assert.Throws<RegraDeNegocioException>(() => Acoes[acao](os));

        Assert.Equal(status, os.Status);
        Assert.Equal(historico, os.Historico.Count);
        Assert.Equal(revisao, os.Revisao);
        Assert.Empty(os.Eventos);
    }

    [Fact]
    public void Existem_os_seis_status_do_enunciado() =>
        Assert.Equal(
            [S.Recebida, S.EmDiagnostico, S.AguardandoAprovacao, S.EmExecucao, S.Finalizada, S.Entregue],
            Enum.GetValues<S>());

    [Fact]
    public void Caminho_feliz_registra_os_seis_status_em_ordem_e_os_marcos_de_tempo()
    {
        var os = OsEm(S.Entregue);

        Assert.Equal(Enum.GetValues<S>(), os.Historico.Select(h => h.Status));
        Assert.Equal(Agora, os.CriadaEm);
        Assert.Equal(Agora, os.InicioExecucaoEm);
        Assert.Equal(Agora, os.FinalizadaEm);
        Assert.Equal(Agora, os.EntregueEm);
    }

    [Fact]
    public void Caminho_feliz_registra_os_eventos_de_dominio()
    {
        var os = OsEm(S.Entregue);

        Assert.Equal(
            [
                typeof(OrdemServicoAberta), typeof(DiagnosticoIniciado), typeof(OrcamentoGerado),
                typeof(OrcamentoAprovado), typeof(OrdemServicoFinalizada), typeof(VeiculoEntregue),
            ],
            os.Eventos.Select(e => e.GetType()));
    }

    [Fact]
    public void Rejeicao_volta_ao_diagnostico_e_o_encerramento_finaliza_sem_execucao()
    {
        var os = OsEm(S.AguardandoAprovacao);

        os.RejeitarOrcamento("Muito caro", Agora);
        Assert.Equal(S.EmDiagnostico, os.Status);
        Assert.IsType<OrcamentoRejeitado>(os.Eventos[^1]);

        os.EncerrarSemExecucao(Agora);

        Assert.Equal(S.Finalizada, os.Status);
        Assert.Null(os.InicioExecucaoEm);
        Assert.Equal(Agora, os.FinalizadaEm);
        Assert.IsType<OrdemServicoEncerradaSemExecucao>(os.Eventos[^1]);
        os.RegistrarEntrega(Agora);
        Assert.Equal(S.Entregue, os.Status);
    }

    [Fact]
    public void Dois_codigos_de_acompanhamento_sao_diferentes_e_tem_128_bits()
    {
        var a = NovaOs();
        var b = NovaOs();

        Assert.Matches("^[0-9a-f]{32}$", a.CodigoAcompanhamento);
        Assert.NotEqual(a.CodigoAcompanhamento, b.CodigoAcompanhamento);
    }
}
