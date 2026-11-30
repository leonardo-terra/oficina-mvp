using System.Text.RegularExpressions;
using Oficina.Domain.Comum;

namespace Oficina.Domain.Cadastro;

public sealed partial record Email
{
    private const int TamanhoMaximo = 254;

    private Email(string valor) => Valor = valor;

    public string Valor { get; }

    public override string ToString() => Valor;

    public static Email Criar(string? entrada)
    {
        var valor = (entrada ?? "").Trim().ToLowerInvariant();
        if (valor.Length > TamanhoMaximo || !Formato().IsMatch(valor))
            throw new DadoInvalidoException("E-mail inválido.");
        return new Email(valor);
    }

    [GeneratedRegex(@"^[^@\s\p{C}]+@[^@\s\p{C}]+\.[^@\s\p{C}]+\z")]
    private static partial Regex Formato();
}
