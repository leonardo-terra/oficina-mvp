using Oficina.Application.Atendimento;
using Oficina.Application.Comum;
using Oficina.Domain.Atendimento;
using Oficina.Domain.Comum;
using Oficina.Domain.Estoque;
using Oficina.UnitTests.Falsos;
using static Oficina.UnitTests.Atendimento.Cenarios;

namespace Oficina.UnitTests.Atendimento;

public class AcompanhamentoServiceTests
{
    private const string Documento1 = "529.982.247-25";
    private const string OutroDocumento = "11.222.333/0001-81";
    private readonly Ambiente _a = new();

    private AcompanhamentoService Publico => _a.Acompanhamento;

    [Fact]
    public async Task Aprovacao_baixa_cada_peca_e_grava_uma_unica_vez()
    {
        var filtro = _a.NovaPeca(35m, 5);
        var oleo = _a.NovaPeca(50m, 4);
        var os = OsAguardando((filtro, 2), (oleo, 4));

        var resultado = await Publico.AprovarAsync(os.CodigoAcompanhamento, new(Documento1), default);

        Assert.Equal("Em execução", resultado.Status);
        Assert.Equal(3, filtro.Saldo);
        Assert.Equal(0, oleo.Saldo);
        Assert.Equal(os.Id, filtro.Movimentacoes.Last().OrdemServicoId);
        Assert.Equal(1, _a.Uow.Gravacoes);
    }

    [Fact]
    public async Task Sem_saldo_a_aprovacao_falha_sem_gravar()
    {
        var os = OsAguardando((_a.NovaPeca(35m, 5), 1), (_a.NovaPeca(50m, 0), 1));

        await Assert.ThrowsAsync<RegraDeNegocioException>(
            () => Publico.AprovarAsync(os.CodigoAcompanhamento, new(Documento1), default));

        Assert.Equal(0, _a.Uow.Gravacoes);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("00000000000000000000000000000000")]
    [InlineData("nao-e-um-codigo")]
    public async Task Codigo_desconhecido_ou_mal_formado_gera_nao_encontrado(string? codigo) =>
        await Assert.ThrowsAsync<NaoEncontradoException>(() => Publico.ConsultarAsync(codigo, default));

    [Fact]
    public async Task Documento_de_outra_pessoa_gera_a_mesma_resposta_de_codigo_inexistente()
    {
        var os = OsAguardando();

        var errado = await Assert.ThrowsAsync<NaoEncontradoException>(
            () => Publico.AprovarAsync(os.CodigoAcompanhamento, new(OutroDocumento), default));
        var inexistente = await Assert.ThrowsAsync<NaoEncontradoException>(
            () => Publico.AprovarAsync(new string('0', 32), new(Documento1), default));
        await Assert.ThrowsAsync<NaoEncontradoException>(
            () => Publico.RejeitarAsync(os.CodigoAcompanhamento, new(OutroDocumento, null), default));

        Assert.Equal(inexistente.Message, errado.Message);
        Assert.Equal(StatusOrdemServico.AguardandoAprovacao, os.Status);
    }

    [Fact]
    public async Task Rejeicao_registra_o_motivo_e_volta_ao_diagnostico()
    {
        var os = OsAguardando();

        var resultado = await Publico.RejeitarAsync(
            os.CodigoAcompanhamento, new(Documento1, "Muito caro"), default);

        Assert.Equal("Em diagnóstico", resultado.Status);
        Assert.Equal("Rejeitado", resultado.Orcamento!.Situacao);
        Assert.Equal("Muito caro", os.OrcamentoAtual!.MotivoRejeicao);
    }

    [Fact]
    public async Task Consulta_mostra_status_placa_orcamento_e_historico()
    {
        var os = OsAguardando();

        var consulta = await Publico.ConsultarAsync(os.CodigoAcompanhamento.ToUpperInvariant(), default);

        Assert.Equal("Aguardando aprovação", consulta.Status);
        Assert.Equal("ABC1D23", consulta.Placa);
        Assert.Equal(100m, consulta.Orcamento!.Total);
        Assert.Equal(
            ["Recebida", "Em diagnóstico", "Aguardando aprovação"], consulta.Historico.Select(h => h.Status));
    }

    [Fact]
    public async Task Notificador_recebe_a_os_do_orcamento_gerado()
    {
        var notificador = new NotificadorFalso();
        var id = Guid.NewGuid();

        await new NotificarOrcamentoGerado(notificador).TratarAsync(new OrcamentoGerado(id, 1, 10m, Agora), default);

        Assert.Equal([id], notificador.Notificadas);
    }

    private OrdemServico OsAguardando(params (ItemEstoque Peca, int Quantidade)[] pecas)
    {
        var cliente = _a.NovoCliente(Documento1);
        var veiculo = _a.NovoVeiculo(cliente.Id, "ABC1D23");
        var os = OrdemServico.Abrir(cliente.Id, veiculo.Id, Agora);
        os.AdicionarServico(_a.NovoServico(100m), 1);
        foreach (var (peca, quantidade) in pecas)
            os.AdicionarPeca(peca, quantidade);
        os.IniciarDiagnostico(Agora);
        os.GerarOrcamento(Agora);
        _a.Ordens.Adicionar(os);
        return os;
    }

    private sealed class NotificadorFalso : INotificadorCliente
    {
        public List<Guid> Notificadas { get; } = [];

        public Task OrcamentoDisponivelAsync(Guid ordemServicoId, CancellationToken ct)
        {
            Notificadas.Add(ordemServicoId);
            return Task.CompletedTask;
        }
    }
}
