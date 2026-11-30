using System.Text.RegularExpressions;
using Oficina.Domain.Comum;

namespace Oficina.Domain.Cadastro;

public enum TipoDocumento
{
    Cpf,
    Cnpj,
}

/// <summary>CPF ou CNPJ (numérico ou alfanumérico) com dígitos verificadores conferidos.</summary>
public sealed partial record Documento
{
    private static readonly int[] PesosCpf1 = [10, 9, 8, 7, 6, 5, 4, 3, 2];
    private static readonly int[] PesosCpf2 = [11, 10, 9, 8, 7, 6, 5, 4, 3, 2];
    private static readonly int[] PesosCnpj1 = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
    private static readonly int[] PesosCnpj2 = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

    private Documento(string valor, TipoDocumento tipo)
    {
        Valor = valor;
        Tipo = tipo;
    }

    public string Valor { get; }

    public TipoDocumento Tipo { get; }

    public string Mascarado => new string('*', Valor.Length - 4) + Valor[^4..];

    public override string ToString() => Mascarado;

    public static Documento Criar(string? entrada)
    {
        var valor = (entrada ?? "").Trim().Replace(".", "").Replace("-", "").Replace("/", "").ToUpperInvariant();

        if (FormatoCpf().IsMatch(valor) && DigitosConferem(valor, PesosCpf1, PesosCpf2))
            return new Documento(valor, TipoDocumento.Cpf);

        if (FormatoCnpj().IsMatch(valor) && DigitosConferem(valor, PesosCnpj1, PesosCnpj2))
            return new Documento(valor, TipoDocumento.Cnpj);

        throw new DadoInvalidoException("CPF ou CNPJ inválido.");
    }

    private static bool DigitosConferem(string valor, int[] pesos1, int[] pesos2) =>
        valor.Distinct().Count() > 1
        && Digito(valor, pesos1) == valor[pesos1.Length] - '0'
        && Digito(valor, pesos2) == valor[pesos2.Length] - '0';

    // No CNPJ alfanumérico cada caractere vale o código ASCII menos 48, o que preserva os dígitos.
    private static int Digito(string valor, int[] pesos)
    {
        var soma = pesos.Select((peso, i) => (valor[i] - '0') * peso).Sum();
        var resto = soma % 11;
        return resto < 2 ? 0 : 11 - resto;
    }

    [GeneratedRegex(@"^[0-9]{11}\z")]
    private static partial Regex FormatoCpf();

    [GeneratedRegex(@"^[A-Z0-9]{12}[0-9]{2}\z")]
    private static partial Regex FormatoCnpj();
}
