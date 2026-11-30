namespace Oficina.Domain.Comum;

public static class Texto
{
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
