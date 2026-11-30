using Oficina.Domain.Cadastro;
using Oficina.Domain.Comum;

namespace Oficina.UnitTests.Cadastro;

public class DocumentoTests
{
    [Theory]
    [InlineData("529.982.247-25", "52998224725", TipoDocumento.Cpf)]
    [InlineData("11.222.333/0001-81", "11222333000181", TipoDocumento.Cnpj)]
    [InlineData("12.ABC.345/01DE-35", "12ABC34501DE35", TipoDocumento.Cnpj)]
    [InlineData(" 12abc34501de35 ", "12ABC34501DE35", TipoDocumento.Cnpj)]
    public void Aceita_e_normaliza_documento_valido(string entrada, string valor, TipoDocumento tipo)
    {
        var d = Documento.Criar(entrada);
        Assert.Equal(valor, d.Valor);
        Assert.Equal(tipo, d.Tipo);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("111.111.111-11")]
    [InlineData("00.000.000/0000-00")]
    [InlineData("529.982.247-24")]
    [InlineData("12.ABC.345/01DE-36")]
    [InlineData("12.ABC.345/01DE-3A")]
    [InlineData("5299822472A")]
    [InlineData("52998224725abc")]
    [InlineData("529#982#247#25")]
    [InlineData("５２９９８２２４７２５")]
    public void Rejeita_documento_invalido(string? entrada) =>
        Assert.Throws<DadoInvalidoException>(() => Documento.Criar(entrada));

    [Fact]
    public void Mascara_o_documento_inclusive_no_ToString()
    {
        var d = Documento.Criar("529.982.247-25");
        Assert.Equal("*******4725", d.Mascarado);
        Assert.Equal(d.Mascarado, d.ToString());
    }

    [Fact]
    public void Documentos_com_mascaras_diferentes_sao_iguais() =>
        Assert.Equal(Documento.Criar("529.982.247-25"), Documento.Criar("52998224725"));
}
