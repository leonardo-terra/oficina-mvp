using System.Net;
using System.Net.Http.Json;

namespace Oficina.IntegrationTests.Infra;

internal sealed record OsAberta(Guid Id, string Codigo, string Documento, string Placa);

/// <summary>Atalhos que montam cenários de atendimento pela própria API.</summary>
internal static class Atalhos
{
    public static async Task<(Guid Id, string Documento)> NovoClienteAsync(this HttpClient http)
    {
        var documento = Dados.Cpf();
        return (await http.CriarAsync("/api/clientes", Dados.Cliente(documento)), documento);
    }

    public static Task<Guid> NovoServicoAsync(this HttpClient http, decimal preco = 100m) =>
        http.CriarAsync("/api/servicos", new { nome = "Serviço " + Dados.Sufixo(), preco });

    public static Task<Guid> NovaPecaAsync(this HttpClient http, int saldo, decimal preco = 35.50m) =>
        http.CriarAsync("/api/itens-estoque", new
        {
            codigo = "P-" + Dados.Sufixo(),
            nome = "Filtro " + Dados.Sufixo(),
            tipo = "Peca",
            preco,
            saldoInicial = saldo,
        });

    public static async Task<OsAberta> AbrirOsAsync(
        this HttpClient http, object[]? servicos = null, object[]? pecas = null)
    {
        var (_, documento) = await http.NovoClienteAsync();
        var placa = Dados.Placa();
        var resposta = await http.PostAsJsonAsync("/api/ordens-servico", new
        {
            documentoCliente = documento,
            veiculo = new { placa, marca = "Fiat", modelo = "Uno", ano = 2020 },
            servicos,
            pecas,
        });
        await resposta.EsperarAsync(HttpStatusCode.Created);
        var corpo = await resposta.JsonAsync();
        return new OsAberta(
            corpo.GetProperty("id").GetGuid(),
            corpo.GetProperty("codigoAcompanhamento").GetString()!,
            documento,
            placa);
    }

    public static object Item(Guid id, int quantidade = 1) => new { id, quantidade };

    /// <summary>POST sem corpo para uma ação da OS, exigindo o status HTTP informado.</summary>
    public static async Task<HttpResponseMessage> AcaoAsync(
        this HttpClient http, Guid osId, string acao, HttpStatusCode esperado = HttpStatusCode.OK)
    {
        var resposta = await http.PostAsync($"/api/ordens-servico/{osId}/{acao}", null);
        await resposta.EsperarAsync(esperado);
        return resposta;
    }

    public static async Task EsperarAsync(this HttpResponseMessage resposta, HttpStatusCode esperado) =>
        Assert.True(resposta.StatusCode == esperado,
            $"Esperado {(int)esperado}, veio {(int)resposta.StatusCode}: {await resposta.Content.ReadAsStringAsync()}");
}
