using Oficina.Application.Catalogo;
using Oficina.Application.Comum;
using Oficina.Domain.Catalogo;
using Oficina.Domain.Comum;
using Oficina.UnitTests.Falsos;

namespace Oficina.UnitTests.Catalogo;

public class ServicoTests
{
    private readonly ServicosEmMemoria _servicos = new();
    private readonly UnitOfWorkFalso _uow = new();

    private ServicoCatalogoService Servico => new(_servicos, _uow);

    [Theory]
    [InlineData(null)]
    [InlineData("  ")]
    public void Rejeita_nome_vazio(string? nome) =>
        Assert.Throws<DadoInvalidoException>(() => ServicoCatalogo.Criar(nome!, "x", Dinheiro.De(10)));

    [Fact]
    public void Descricao_e_opcional()
    {
        var servico = ServicoCatalogo.Criar(" Troca de óleo ", null!, Dinheiro.De(120));

        Assert.Equal("Troca de óleo", servico.Nome);
        Assert.Equal("", servico.Descricao);
    }

    [Fact]
    public async Task Nome_duplicado_sem_diferenciar_maiusculas_gera_conflito()
    {
        await Servico.CriarAsync(new("Alinhamento", null, 90m), default);

        await Assert.ThrowsAsync<ConflitoException>(() => Servico.CriarAsync(new("ALINHAMENTO", null, 90m), default));
    }

    [Fact]
    public async Task Atualizar_pode_manter_o_proprio_nome_mas_nao_tomar_o_de_outro()
    {
        var alinhamento = await Servico.CriarAsync(new("Alinhamento", null, 90m), default);
        await Servico.CriarAsync(new("Balanceamento", null, 80m), default);

        var atualizado = await Servico.AtualizarAsync(alinhamento.Id, new("alinhamento", "3D", 95m), default);

        Assert.Equal(95m, atualizado.Preco);
        await Assert.ThrowsAsync<ConflitoException>(
            () => Servico.AtualizarAsync(alinhamento.Id, new("balanceamento", null, 1m), default));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(-1.0)]
    [InlineData(1.005)]
    public async Task Preco_ausente_ou_invalido_gera_dado_invalido(double? preco) =>
        await Assert.ThrowsAsync<DadoInvalidoException>(
            () => Servico.CriarAsync(new("Revisão", null, (decimal?)preco), default));

    [Fact]
    public async Task Servico_inexistente_gera_nao_encontrado() =>
        await Assert.ThrowsAsync<NaoEncontradoException>(() => Servico.ExcluirAsync(Guid.NewGuid(), default));
}
