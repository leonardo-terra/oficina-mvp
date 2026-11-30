using Oficina.Domain.Cadastro;
using Oficina.Domain.Comum;

namespace Oficina.UnitTests.Cadastro;

public class EmailTests
{
    [Fact]
    public void Normaliza_espacos_e_maiusculas() =>
        Assert.Equal("ana@exemplo.com", Email.Criar(" Ana@Exemplo.com ").Valor);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("ana")]
    [InlineData("ana@")]
    [InlineData("@exemplo.com")]
    [InlineData("ana maria@exemplo.com")]
    public void Rejeita_email_invalido(string? entrada) =>
        Assert.Throws<DadoInvalidoException>(() => Email.Criar(entrada));

    [Fact]
    public void Rejeita_email_com_mais_de_254_caracteres() =>
        Assert.Throws<DadoInvalidoException>(() => Email.Criar(new string('a', 250) + "@x.com"));
}
