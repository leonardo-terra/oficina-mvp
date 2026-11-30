using System.Net;
using System.Net.Http.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Hosting;
using Oficina.IntegrationTests.Infra;
using static Oficina.IntegrationTests.Infra.Atalhos;

namespace Oficina.IntegrationTests;

[Collection(ColecaoApi.Nome)]
public class AcompanhamentoTests(OficinaApiFactory api)
{
    [Fact]
    public async Task Documento_errado_e_codigo_inexistente_retornam_404_igual()
    {
        var http = await api.CriarClienteAdminAsync();
        var cliente = api.CreateClient();
        var os = await http.AbrirOsAguardandoAsync([Item(await http.NovoServicoAsync())]);

        var documentoErrado = await cliente.AprovarAsync(os with { Documento = Dados.Cpf() });
        var codigoInexistente = await cliente.AprovarAsync(os with { Codigo = new string('0', 32) });

        Assert.Equal(HttpStatusCode.NotFound, documentoErrado.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, codigoInexistente.StatusCode);
        Assert.Equal(await SemTraceId(documentoErrado), await SemTraceId(codigoInexistente));
    }

    [Fact]
    public async Task Resposta_publica_nao_contem_dados_pessoais_nem_ids_internos()
    {
        var http = await api.CriarClienteAdminAsync();
        var servico = await http.NovoServicoAsync();
        var peca = await http.NovaPecaAsync(saldo: 1);
        var os = await http.AbrirOsAguardandoAsync([Item(servico)], [Item(peca)]);
        var detalhe = await (await http.PostAsJsonAsync("/api/clientes/consulta", new { documento = os.Documento }))
            .JsonAsync();

        var resposta = await api.CreateClient().GetAsync($"/api/acompanhamento/{os.Codigo}");
        var corpo = await resposta.Content.ReadAsStringAsync();

        Assert.True(resposta.Headers.CacheControl!.NoStore);
        foreach (var proibido in new[]
                 {
                     os.Documento, os.Id.ToString(), servico.ToString(), peca.ToString(),
                     detalhe.GetProperty("id").GetString()!, "cliente@exemplo.com", "11999990000",
                 })
        {
            Assert.DoesNotContain(proibido, corpo, StringComparison.OrdinalIgnoreCase);
        }
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"documento\":\"123\"}")]
    [InlineData("null")]
    public async Task Decisao_sem_documento_valido_retorna_400(string json)
    {
        var resposta = await api.CreateClient().PostAsync(
            $"/api/acompanhamento/{new string('0', 32)}/orcamento/aprovacao",
            new StringContent(json, System.Text.Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
    }

    [Fact]
    public async Task Acompanhamento_e_limitado_por_taxa()
    {
        using var limitada = api.WithWebHostBuilder(b => b.UseSetting("RateLimit:PorMinuto", "2"));
        var cliente = limitada.CreateClient();
        var status = new List<HttpStatusCode>();
        for (var i = 0; i < 3; i++)
            status.Add((await cliente.GetAsync($"/api/acompanhamento/{new string('0', 32)}")).StatusCode);

        Assert.Equal(
            [HttpStatusCode.NotFound, HttpStatusCode.NotFound, HttpStatusCode.TooManyRequests], status);
    }

    private static async Task<string> SemTraceId(HttpResponseMessage resposta)
    {
        var json = JsonNode.Parse(await resposta.Content.ReadAsStringAsync())!.AsObject();
        json.Remove("traceId");
        return json.ToJsonString();
    }
}
