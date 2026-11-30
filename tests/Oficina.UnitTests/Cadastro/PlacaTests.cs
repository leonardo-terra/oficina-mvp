using Oficina.Domain.Cadastro;
using Oficina.Domain.Comum;

namespace Oficina.UnitTests.Cadastro;

public class PlacaTests
{
    [Theory]
    [InlineData("ABC1234", "ABC1234")]
    [InlineData("abc-1234", "ABC1234")]
    [InlineData("ABC1D23", "ABC1D23")]
    [InlineData(" abc-1d23 ", "ABC1D23")]
    public void Aceita_placa_antiga_e_mercosul(string entrada, string valor) =>
        Assert.Equal(valor, Placa.Criar(entrada).Valor);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("AB12345")]
    [InlineData("ABC12345")]
    [InlineData("ABCD123")]
    [InlineData("AB-C1234")]
    [InlineData("ABC 1234")]
    [InlineData("ABC１２３４")]
    public void Rejeita_placa_invalida(string? entrada) =>
        Assert.Throws<DadoInvalidoException>(() => Placa.Criar(entrada));
}
