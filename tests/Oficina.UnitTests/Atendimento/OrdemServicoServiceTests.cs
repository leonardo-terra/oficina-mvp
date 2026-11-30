using Oficina.Application.Atendimento;
using Oficina.Application.Comum;
using Oficina.Domain.Atendimento;
using Oficina.Domain.Cadastro;
using Oficina.Domain.Comum;
using Oficina.UnitTests.Falsos;

namespace Oficina.UnitTests.Atendimento;

public class OrdemServicoServiceTests
{
    private const string Documento1 = "529.982.247-25";
    private readonly Ambiente _a = new();

    [Fact]
    public async Task Abre_os_com_veiculo_novo_em_uma_unica_gravacao()
    {
        _a.NovoCliente(Documento1);
        var servico = _a.NovoServico(100m);

        var aberta = await _a.Servico.AbrirAsync(
            new(Documento1, new("ABC1D23", "Fiat", "Uno", 2020), [new(servico.Id, 1)], null), default);

        Assert.Equal(StatusOrdemServico.Recebida, aberta.Status);
        Assert.Equal(32, aberta.CodigoAcompanhamento.Length);
        Assert.Single(_a.Veiculos.Itens);
        Assert.Single(_a.Ordens.Itens.Single().Servicos);
        Assert.Equal(1, _a.Uow.Gravacoes);
    }

    [Fact]
    public async Task Reaproveita_veiculo_do_proprio_cliente_sem_exigir_marca()
    {
        var cliente = _a.NovoCliente(Documento1);
        var veiculo = _a.NovoVeiculo(cliente.Id, "ABC1D23");

        await _a.Servico.AbrirAsync(new(Documento1, new("abc-1d23", null, null, null), null, null), default);

        Assert.Single(_a.Veiculos.Itens);
        Assert.Equal(veiculo.Id, _a.Ordens.Itens.Single().VeiculoId);
    }

    [Fact]
    public async Task Veiculo_de_outro_cliente_gera_conflito()
    {
        _a.NovoCliente(Documento1);
        _a.NovoVeiculo(Guid.NewGuid(), "ABC1D23");

        await Assert.ThrowsAsync<ConflitoException>(() => _a.Servico.AbrirAsync(Pedido(), default));
        Assert.Equal(0, _a.Uow.Gravacoes);
    }

    [Fact]
    public async Task Cliente_inexistente_gera_nao_encontrado()
    {
        var erro = await Assert.ThrowsAsync<NaoEncontradoException>(() => _a.Servico.AbrirAsync(Pedido(), default));

        Assert.Contains("/api/clientes", erro.Message);
        Assert.DoesNotContain("52998224725", erro.Message);
    }

    [Fact]
    public async Task Item_inexistente_nao_grava_nada()
    {
        _a.NovoCliente(Documento1);

        await Assert.ThrowsAsync<NaoEncontradoException>(
            () => _a.Servico.AbrirAsync(Pedido(servicos: [new(Guid.NewGuid(), 1)]), default));
        await Assert.ThrowsAsync<NaoEncontradoException>(
            () => _a.Servico.AbrirAsync(Pedido(pecas: [new(Guid.NewGuid(), 1)]), default));

        Assert.Equal(0, _a.Uow.Gravacoes);
        Assert.Empty(_a.Ordens.Itens);
    }

    [Fact]
    public async Task Pedido_mal_formado_gera_dado_invalido()
    {
        _a.NovoCliente(Documento1);

        await Assert.ThrowsAsync<DadoInvalidoException>(
            () => _a.Servico.AbrirAsync(new(Documento1, null, null, null), default));
        await Assert.ThrowsAsync<DadoInvalidoException>(
            () => _a.Servico.AbrirAsync(new(Documento1, new("ABC1D23", null, null, null), null, null), default));
        await Assert.ThrowsAsync<DadoInvalidoException>(
            () => _a.Servico.AbrirAsync(Pedido(servicos: [null!]), default));
        await Assert.ThrowsAsync<DadoInvalidoException>(() => _a.Servico.AbrirAsync(
            Pedido(pecas: [.. Enumerable.Repeat(new ItemSolicitadoDto(Guid.NewGuid(), 1), 101)]), default));
    }

    [Fact]
    public async Task Inclui_e_remove_itens_e_404_para_o_que_nao_existe()
    {
        _a.NovoCliente(Documento1);
        var servico = _a.NovoServico(100m);
        var peca = _a.NovaPeca(10m, 5);
        var os = await _a.Servico.AbrirAsync(Pedido(), default);
        await _a.Servico.IniciarDiagnosticoAsync(os.Id, default);

        await _a.Servico.AdicionarServicoAsync(os.Id, new(servico.Id, 1), default);
        var comPeca = await _a.Servico.AdicionarPecaAsync(os.Id, new(peca.Id, 2), default);

        Assert.Equal(2, Assert.Single(comPeca.Pecas).Quantidade);
        Assert.Single(comPeca.Servicos);
        var semServico = await _a.Servico.RemoverServicoAsync(os.Id, servico.Id, default);
        Assert.Empty(semServico.Servicos);
        await Assert.ThrowsAsync<NaoEncontradoException>(
            () => _a.Servico.RemoverServicoAsync(os.Id, servico.Id, default));
        await Assert.ThrowsAsync<NaoEncontradoException>(
            () => _a.Servico.IniciarDiagnosticoAsync(Guid.NewGuid(), default));
    }

    private static AbrirOsRequest Pedido(
        IReadOnlyList<ItemSolicitadoDto>? servicos = null, IReadOnlyList<ItemSolicitadoDto>? pecas = null) =>
        new(Documento1, new("ABC1D23", "Fiat", "Uno", 2020), servicos, pecas);
}
