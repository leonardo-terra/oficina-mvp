using Oficina.Domain.Comum;

namespace Oficina.UnitTests;

public class DinheiroTests
{
    [Theory]
    [InlineData(-0.01)]
    [InlineData(1.005)]
    [InlineData(10000000000)]
    public void Rejeita_dinheiro_invalido(double v) =>
        Assert.Throws<DadoInvalidoException>(() => Dinheiro.De((decimal)v));

    [Fact]
    public void Soma_e_multiplica_sem_perder_centavos()
    {
        var total = Dinheiro.Zero + Dinheiro.De(120m) + Dinheiro.De(35.50m) * 3;
        Assert.Equal(226.50m, total.Valor);
    }

    [Fact]
    public void Operacao_que_estoura_o_limite_e_rejeitada() =>
        Assert.Throws<DadoInvalidoException>(() => Dinheiro.De(9999999999.99m) * 2);
}
