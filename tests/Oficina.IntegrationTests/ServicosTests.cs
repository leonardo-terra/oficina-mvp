using System.Net;
using System.Net.Http.Json;
using Oficina.IntegrationTests.Infra;

namespace Oficina.IntegrationTests;

[Collection(ColecaoApi.Nome)]
public class ServicosTests(OficinaApiFactory api)
{
    [Fact]
    public async Task Ciclo_completo_de_servico()
    {
        var http = await api.CriarClienteAdminAsync();
        var nome = "Troca de óleo " + Dados.Sufixo();

        var id = await http.CriarAsync("/api/servicos", new { nome, descricao = "Inclui filtro", preco = 120.50m });

        var obtido = await (await http.GetAsync($"/api/servicos/{id}")).JsonAsync();
        Assert.Equal(120.50m, obtido.GetProperty("preco").GetDecimal());

        var atualizado = await http.PutAsJsonAsync($"/api/servicos/{id}", new { nome, descricao = "", preco = 130m });
        Assert.Equal(HttpStatusCode.OK, atualizado.StatusCode);
        var relido = await (await http.GetAsync($"/api/servicos/{id}")).JsonAsync();
        Assert.Equal(130m, relido.GetProperty("preco").GetDecimal());

        var lista = await (await http.GetAsync("/api/servicos?tamanho=100")).JsonAsync();
        Assert.True(lista.GetProperty("total").GetInt32() >= 1);

        Assert.Equal(HttpStatusCode.NoContent, (await http.DeleteAsync($"/api/servicos/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await http.GetAsync($"/api/servicos/{id}")).StatusCode);
    }

    [Fact]
    public async Task Nome_duplicado_e_dados_invalidos()
    {
        var http = await api.CriarClienteAdminAsync();
        var nome = "Alinhamento " + Dados.Sufixo();
        await http.CriarAsync("/api/servicos", new { nome, preco = 90m });

        var repetido = await http.PostAsJsonAsync("/api/servicos", new { nome = nome.ToUpperInvariant(), preco = 90m });
        var semNome = await http.PostAsJsonAsync("/api/servicos", new { preco = 90m });
        var precoNegativo = await http.PostAsJsonAsync("/api/servicos", new { nome = nome + "x", preco = -1m });
        var tresCasas = await http.PostAsJsonAsync("/api/servicos", new { nome = nome + "y", preco = 1.005m });

        Assert.Equal(HttpStatusCode.Conflict, repetido.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, semNome.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, precoNegativo.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, tresCasas.StatusCode);
    }

    [Fact]
    public async Task Sem_token_retorna_401() =>
        Assert.Equal(HttpStatusCode.Unauthorized, (await api.CreateClient().GetAsync("/api/servicos")).StatusCode);
}
