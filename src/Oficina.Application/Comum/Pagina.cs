using Oficina.Domain.Comum;

namespace Oficina.Application.Comum;

public sealed record Pagina<T>(IReadOnlyList<T> Itens, int Numero, int Tamanho, int Total)
{
    public Pagina<TDestino> Converter<TDestino>(Func<T, TDestino> conversor) =>
        new([.. Itens.Select(conversor)], Numero, Tamanho, Total);
}

public static class Paginacao
{
    public const int TamanhoPadrao = 20;
    public const int TamanhoMaximo = 100;
    private const int NumeroMaximo = 1_000_000;

    public static void Validar(int pagina, int tamanho)
    {
        if (pagina is < 1 or > NumeroMaximo)
            throw new DadoInvalidoException($"A página deve estar entre 1 e {NumeroMaximo}.");
        if (tamanho is < 1 or > TamanhoMaximo)
            throw new DadoInvalidoException($"O tamanho da página deve estar entre 1 e {TamanhoMaximo}.");
    }
}
