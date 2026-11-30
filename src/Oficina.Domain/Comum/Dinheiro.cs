namespace Oficina.Domain.Comum;

/// <summary>Valor monetário não negativo, com no máximo 2 casas (numeric(12,2)).</summary>
public sealed record Dinheiro
{
    private const decimal Maximo = 9_999_999_999.99m;

    private Dinheiro(decimal valor) => Valor = valor;

    public decimal Valor { get; }

    public static Dinheiro Zero { get; } = new(0m);

    public static Dinheiro De(decimal valor)
    {
        if (valor < 0 || valor > Maximo)
            throw new DadoInvalidoException($"Valor monetário deve estar entre 0 e {Maximo}.");
        if (decimal.Round(valor, 2) != valor)
            throw new DadoInvalidoException("Valor monetário aceita no máximo 2 casas decimais.");
        return new Dinheiro(valor);
    }

    public static Dinheiro operator +(Dinheiro a, Dinheiro b) => De(a.Valor + b.Valor);

    public static Dinheiro operator *(Dinheiro a, int quantidade) => De(a.Valor * quantidade);
}
