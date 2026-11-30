using System.Text.RegularExpressions;
using Oficina.Domain.Comum;

namespace Oficina.Domain.Cadastro;

/// <summary>Placa no padrão antigo (ABC1234) ou Mercosul (ABC1D23).</summary>
public sealed partial record Placa
{
    private Placa(string valor) => Valor = valor;

    public string Valor { get; }

    public override string ToString() => Valor;

    public static Placa Criar(string? entrada)
    {
        var casamento = Formato().Match((entrada ?? "").Trim().ToUpperInvariant());
        return casamento.Success
            ? new Placa(casamento.Groups[1].Value + casamento.Groups[2].Value)
            : throw new DadoInvalidoException("Placa inválida. Use ABC1234 ou ABC1D23.");
    }

    [GeneratedRegex(@"^([A-Z]{3})-?([0-9][A-Z0-9][0-9]{2})\z")]
    private static partial Regex Formato();
}
