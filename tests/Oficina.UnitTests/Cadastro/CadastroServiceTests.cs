using Oficina.Application.Cadastro;
using Oficina.Application.Comum;
using Oficina.Domain.Comum;
using Oficina.UnitTests.Falsos;

namespace Oficina.UnitTests.Cadastro;

public class CadastroServiceTests
{
    private readonly ClientesEmMemoria _clientes = new();
    private readonly VeiculosEmMemoria _veiculos = new();
    private readonly UnitOfWorkFalso _uow = new();

    private ClienteService Clientes => new(_clientes, _uow);

    private VeiculoService Veiculos => new(_veiculos, _clientes, _uow, TimeProvider.System);

    [Fact]
    public async Task Documento_duplicado_com_mascara_diferente_gera_conflito()
    {
        await Clientes.CriarAsync(Pedido("529.982.247-25"), default);

        await Assert.ThrowsAsync<ConflitoException>(() => Clientes.CriarAsync(Pedido("52998224725"), default));
        Assert.Single(_clientes.Itens);
    }

    [Fact]
    public async Task Cliente_inexistente_gera_nao_encontrado()
    {
        await Assert.ThrowsAsync<NaoEncontradoException>(() => Clientes.ObterAsync(Guid.NewGuid(), default));
        await Assert.ThrowsAsync<NaoEncontradoException>(() => Clientes.ExcluirAsync(Guid.NewGuid(), default));
        await Assert.ThrowsAsync<NaoEncontradoException>(
            () => Clientes.ConsultarPorDocumentoAsync("529.982.247-25", default));
    }

    [Fact]
    public async Task Veiculo_de_cliente_inexistente_gera_nao_encontrado()
    {
        var pedido = new VeiculoRequest(Guid.NewGuid(), "ABC1D23", "Fiat", "Uno", 2020);

        await Assert.ThrowsAsync<NaoEncontradoException>(() => Veiculos.CriarAsync(pedido, default));
        Assert.Equal(0, _uow.Gravacoes);
    }

    [Fact]
    public async Task Placa_duplicada_gera_conflito()
    {
        var cliente = await Clientes.CriarAsync(Pedido("529.982.247-25"), default);
        await Veiculos.CriarAsync(new(cliente.Id, "ABC1D23", "Fiat", "Uno", 2020), default);

        await Assert.ThrowsAsync<ConflitoException>(
            () => Veiculos.CriarAsync(new(cliente.Id, "abc-1d23", "VW", "Gol", 2021), default));
    }

    [Fact]
    public async Task Veiculo_sem_ano_ou_sem_cliente_gera_dado_invalido()
    {
        await Assert.ThrowsAsync<DadoInvalidoException>(
            () => Veiculos.CriarAsync(new(Guid.NewGuid(), "ABC1D23", "Fiat", "Uno", null), default));
        await Assert.ThrowsAsync<DadoInvalidoException>(
            () => Veiculos.CriarAsync(new(null, "ABC1D23", "Fiat", "Uno", 2020), default));
    }

    [Theory]
    [InlineData(0, 20)]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    [InlineData(int.MaxValue, 100)]
    public async Task Paginacao_fora_da_faixa_gera_dado_invalido(int pagina, int tamanho) =>
        await Assert.ThrowsAsync<DadoInvalidoException>(() => Clientes.ListarAsync(pagina, tamanho, default));

    private static ClienteRequest Pedido(string documento) => new("Ana", documento, "ana@exemplo.com", "11999990000");
}
