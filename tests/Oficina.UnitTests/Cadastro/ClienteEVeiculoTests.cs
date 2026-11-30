using Oficina.Domain.Cadastro;
using Oficina.Domain.Comum;

namespace Oficina.UnitTests.Cadastro;

public class ClienteEVeiculoTests
{
    private const int AnoAtual = 2026;

    [Fact]
    public void Cria_cliente_aparando_textos()
    {
        var cliente = NovoCliente(" Ana Souza ", " 11999990000 ");

        Assert.Equal("Ana Souza", cliente.Nome);
        Assert.Equal("11999990000", cliente.Telefone);
        Assert.NotEqual(Guid.Empty, cliente.Id);
    }

    [Theory]
    [InlineData(null, "11999990000")]
    [InlineData("   ", "11999990000")]
    [InlineData("Ana", null)]
    [InlineData("Ana", "")]
    [InlineData("Ana", "123456789012345678901")]
    public void Rejeita_cliente_com_texto_invalido(string? nome, string? telefone) =>
        Assert.Throws<DadoInvalidoException>(() => NovoCliente(nome!, telefone!));

    [Fact]
    public void Atualizar_mantem_o_documento_e_nao_altera_nada_quando_invalido()
    {
        var cliente = NovoCliente("Ana", "11999990000");

        Assert.Throws<DadoInvalidoException>(() => cliente.Atualizar("Bia", Email.Criar("bia@x.com"), ""));

        Assert.Equal("Ana", cliente.Nome);
        Assert.Equal("ana@exemplo.com", cliente.Email.Valor);
        Assert.Equal("52998224725", cliente.Documento.Valor);
    }

    [Theory]
    [InlineData(1900)]
    [InlineData(AnoAtual + 1)]
    public void Aceita_ano_nos_limites(int ano) => Assert.Equal(ano, NovoVeiculo(ano: ano).Ano);

    [Theory]
    [InlineData(1899)]
    [InlineData(AnoAtual + 2)]
    [InlineData(0)]
    public void Rejeita_ano_fora_da_faixa(int ano) =>
        Assert.Throws<DadoInvalidoException>(() => NovoVeiculo(ano: ano));

    [Theory]
    [InlineData(null, "Uno")]
    [InlineData("", "Uno")]
    [InlineData("Fiat", null)]
    [InlineData("Fiat", " ")]
    public void Rejeita_marca_ou_modelo_vazios(string? marca, string? modelo) =>
        Assert.Throws<DadoInvalidoException>(() => NovoVeiculo(marca!, modelo!));

    private static Cliente NovoCliente(string nome, string telefone) =>
        Cliente.Criar(nome, Documento.Criar("529.982.247-25"), Email.Criar("ana@exemplo.com"), telefone);

    private static Veiculo NovoVeiculo(string marca = "Fiat", string modelo = "Uno", int ano = 2020) =>
        Veiculo.Criar(Guid.NewGuid(), Placa.Criar("ABC1D23"), marca, modelo, ano, AnoAtual);
}
