using Oficina.Application.Atendimento;
using Oficina.Application.Auth;
using Oficina.Application.Cadastro;
using Oficina.Application.Catalogo;
using Oficina.Application.Comum;
using Oficina.Application.Estoque;
using Oficina.Domain.Atendimento;
using Oficina.Domain.Comum;
using Oficina.Domain.Estoque;
using Oficina.UnitTests.Atendimento;
using Oficina.UnitTests.Falsos;

namespace Oficina.UnitTests;

public class CasosDeUsoTests
{
    private const string Documento1 = "529.982.247-25";
    private readonly Ambiente _a = new();

    private ClienteService Clientes => new(_a.Clientes, _a.Uow);

    private VeiculoService Veiculos => new(_a.Veiculos, _a.Clientes, _a.Uow, TimeProvider.System);

    private ServicoCatalogoService Catalogo => new(_a.Servicos, _a.Uow);

    private EstoqueService Estoque => new(_a.Itens, _a.Uow, TimeProvider.System);

    [Theory]
    [InlineData(" ADMIN@oficina.test ", "senha-certa", true)]
    [InlineData("admin@oficina.test", "senha-errada", false)]
    [InlineData("outro@oficina.test", "senha-certa", false)]
    [InlineData(null, null, false)]
    public async Task Login_so_gera_token_com_email_e_senha_corretos(string? email, string? senha, bool autentica)
    {
        var auth = new AuthService(new UsuarioUnico(), new SenhaFalsa(), new TokenFalso());

        var token = await auth.LoginAsync(email, senha, default);

        Assert.Equal(autentica, token is not null);
    }

    [Fact]
    public async Task Cliente_pode_ser_consultado_listado_atualizado_e_excluido()
    {
        var criado = await Clientes.CriarAsync(new("Ana", Documento1, "ana@exemplo.com", "11999990000"), default);

        Assert.Equal(criado, await Clientes.ConsultarPorDocumentoAsync("52998224725", default));
        Assert.Equal(criado, Assert.Single((await Clientes.ListarAsync(1, 20, default)).Itens));
        var atualizado = await Clientes.AtualizarAsync(
            criado.Id, new("Ana Maria", "am@exemplo.com", "11888880000"), default);
        Assert.Equal("Ana Maria", (await Clientes.ObterAsync(criado.Id, default)).Nome);
        Assert.Equal(criado.Documento, atualizado.Documento);

        await Clientes.ExcluirAsync(criado.Id, default);

        Assert.Empty(_a.Clientes.Itens);
        Assert.Equal(3, _a.Uow.Gravacoes);
    }

    [Fact]
    public async Task Veiculo_pode_ser_listado_atualizado_e_excluido()
    {
        var cliente = _a.NovoCliente(Documento1);
        var criado = await Veiculos.CriarAsync(new(cliente.Id, "ABC1D23", "Fiat", "Uno", 2020), default);

        Assert.Equal(criado, Assert.Single((await Veiculos.ListarAsync(cliente.Id, 1, 20, default)).Itens));
        Assert.Empty((await Veiculos.ListarAsync(Guid.NewGuid(), 1, 20, default)).Itens);
        await Veiculos.AtualizarAsync(criado.Id, new("VW", "Gol", 2021), default);
        Assert.Equal("Gol", (await Veiculos.ObterAsync(criado.Id, default)).Modelo);
        await Assert.ThrowsAsync<DadoInvalidoException>(
            () => Veiculos.AtualizarAsync(criado.Id, new("VW", "Gol", null), default));

        await Veiculos.ExcluirAsync(criado.Id, default);

        await Assert.ThrowsAsync<NaoEncontradoException>(() => Veiculos.ObterAsync(criado.Id, default));
    }

    [Fact]
    public async Task Servico_pode_ser_consultado_listado_e_excluido()
    {
        var criado = await Catalogo.CriarAsync(new("Revisão", "Completa", 200m), default);

        Assert.Equal(criado, await Catalogo.ObterAsync(criado.Id, default));
        Assert.Equal(criado, Assert.Single((await Catalogo.ListarAsync(1, 20, default)).Itens));
        await Catalogo.ExcluirAsync(criado.Id, default);

        Assert.Empty(_a.Servicos.Itens);
    }

    [Fact]
    public async Task Item_de_estoque_pode_ser_listado_atualizado_e_excluido_sem_saidas()
    {
        var criado = await Estoque.CriarAsync(new("OLE-1", "Óleo", TipoItem.Insumo, 48m, 3), default);

        Assert.Equal(criado, Assert.Single((await Estoque.ListarAsync(1, 20, default)).Itens));
        var atualizado = await Estoque.AtualizarAsync(criado.Id, new("Óleo 5W30", TipoItem.Insumo, 52m), default);
        Assert.Equal((52m, 3), (atualizado.Preco, atualizado.Saldo));
        var movimento = Assert.Single((await Estoque.ListarMovimentacoesAsync(criado.Id, 1, 20, default)).Itens);
        Assert.Equal(TipoMovimentacao.Entrada, movimento.Tipo);

        await Estoque.ExcluirAsync(criado.Id, default);

        Assert.Empty(_a.Itens.Itens);
    }

    [Fact]
    public async Task Administracao_conduz_a_os_do_orcamento_a_entrega()
    {
        _a.NovoCliente(Documento1);
        var servico = _a.NovoServico(100m);
        var peca = _a.NovaPeca(25m, 4);
        var aberta = await _a.Servico.AbrirAsync(
            new(Documento1, new("ABC1D23", "Fiat", "Uno", 2020), [new(servico.Id, 1)], [new(peca.Id, 2)]), default);
        await _a.Servico.IniciarDiagnosticoAsync(aberta.Id, default);
        await _a.Servico.RemoverPecaAsync(aberta.Id, peca.Id, default);
        await _a.Servico.AdicionarPecaAsync(aberta.Id, new(peca.Id, 3), default);

        var orcamento = await _a.Servico.GerarOrcamentoAsync(aberta.Id, default);

        Assert.Equal(175m, orcamento.Total);
        Assert.Equal([100m, 75m], orcamento.Linhas.Select(l => l.Subtotal));
        await _a.Acompanhamento.AprovarAsync(aberta.CodigoAcompanhamento, new(Documento1), default);
        Assert.Equal(StatusOrdemServico.Finalizada, (await _a.Servico.FinalizarAsync(aberta.Id, default)).Status);
        Assert.Equal(
            StatusOrdemServico.Entregue, (await _a.Servico.RegistrarEntregaAsync(aberta.Id, default)).Status);
    }

    [Fact]
    public async Task Administracao_encerra_a_os_recusada()
    {
        var cliente = _a.NovoCliente(Documento1);
        var veiculo = _a.NovoVeiculo(cliente.Id, "ABC1D23");
        var os = OrdemServico.Abrir(cliente.Id, veiculo.Id, Cenarios.Agora);
        os.AdicionarServico(_a.NovoServico(10m), 1);
        os.IniciarDiagnostico(Cenarios.Agora);
        os.GerarOrcamento(Cenarios.Agora);
        os.RejeitarOrcamento(null, Cenarios.Agora);
        _a.Ordens.Adicionar(os);

        var resultado = await _a.Servico.EncerrarSemExecucaoAsync(os.Id, default);

        Assert.Equal(StatusOrdemServico.Finalizada, resultado.Status);
        Assert.Equal(1, _a.Uow.Gravacoes);
    }

    private sealed class UsuarioUnico : IUsuarioRepository
    {
        private static readonly Usuario Admin = new("admin@oficina.test", "senha-certa");

        public Task<Usuario?> ObterPorEmailAsync(string email, CancellationToken ct) =>
            Task.FromResult(email == Admin.Email ? Admin : null);
    }

    private sealed class SenhaFalsa : IVerificadorSenha
    {
        public string Gerar(string senha) => senha;

        public bool Confere(string? hash, string senha) => hash == senha;
    }

    private sealed class TokenFalso : IGeradorToken
    {
        public TokenGerado Gerar(Usuario usuario) => new("token", Cenarios.Agora);
    }
}
