namespace Oficina.Domain.Comum;

public static class Texto
{
    /// <summary>Texto que pode ficar vazio; devolve cadeia vazia quando ausente.</summary>
    public static string Opcional(string? valor, string campo, int tamanhoMaximo) =>
        string.IsNullOrWhiteSpace(valor) ? "" : Obrigatorio(valor, campo, tamanhoMaximo);

    public static string Obrigatorio(string? valor, string campo, int tamanhoMaximo)
    {
        var aparado = (valor ?? "").Trim();
        if (aparado.Length == 0)
            throw new DadoInvalidoException($"{campo} é obrigatório.");
        if (aparado.Length > tamanhoMaximo)
            throw new DadoInvalidoException($"{campo} deve ter no máximo {tamanhoMaximo} caracteres.");
        if (aparado.Any(char.IsControl))
            throw new DadoInvalidoException($"{campo} contém caracteres inválidos.");
        return aparado;
    }
}
