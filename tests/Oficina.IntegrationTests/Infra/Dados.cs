using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text.Json;

namespace Oficina.IntegrationTests.Infra;

/// <summary>Dados fictícios e únicos: os testes compartilham o mesmo banco.</summary>
internal static class Dados
{
    public static string Cpf()
    {
        var digitos = Enumerable.Range(0, 9).Select(_ => RandomNumberGenerator.GetInt32(10)).ToList();
        for (var i = 0; i < 2; i++)
        {
            var resto = digitos.Select((d, posicao) => d * (digitos.Count + 1 - posicao)).Sum() % 11;
            digitos.Add(resto < 2 ? 0 : 11 - resto);
        }

        return string.Concat(digitos);
    }

    public static string Placa() => $"{Letra()}{Letra()}{Letra()}{Digito()}{Letra()}{Digito()}{Digito()}";

    public static string Sufixo() => Guid.NewGuid().ToString("N")[..12];

    public static object Cliente(string? documento = null) => new
    {
        nome = "Cliente " + Sufixo(),
        documento = documento ?? Cpf(),
        email = "cliente@exemplo.com",
        telefone = "11999990000",
    };

    /// <summary>Faz um POST que precisa dar 201 e devolve o id criado.</summary>
    public static async Task<Guid> CriarAsync(this HttpClient http, string rota, object corpo)
    {
        var resposta = await http.PostAsJsonAsync(rota, corpo);
        Assert.True(resposta.StatusCode == HttpStatusCode.Created,
            $"{rota}: {(int)resposta.StatusCode} {await resposta.Content.ReadAsStringAsync()}");
        return (await resposta.JsonAsync()).GetProperty("id").GetGuid();
    }

    public static Task<JsonElement> JsonAsync(this HttpResponseMessage resposta) =>
        resposta.Content.ReadFromJsonAsync<JsonElement>();

    private static char Letra() => (char)('A' + RandomNumberGenerator.GetInt32(26));

    private static int Digito() => RandomNumberGenerator.GetInt32(10);
}
