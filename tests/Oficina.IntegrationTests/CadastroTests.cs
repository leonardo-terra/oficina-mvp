using System.Net;
using System.Net.Http.Json;
using System.Text;
using Oficina.IntegrationTests.Infra;

namespace Oficina.IntegrationTests;

[Collection(ColecaoApi.Nome)]
public class CadastroTests(OficinaApiFactory api)
{
    [Fact]
    public async Task Ciclo_completo_de_cliente()
    {
        var http = await api.CriarClienteAdminAsync();
        var documento = Dados.Cpf();

        var criado = await http.PostAsJsonAsync("/api/clientes", Dados.Cliente(documento));
        Assert.Equal(HttpStatusCode.Created, criado.StatusCode);
        var id = (await criado.JsonAsync()).GetProperty("id").GetGuid();
        Assert.EndsWith($"/api/clientes/{id}", criado.Headers.Location!.ToString(), StringComparison.OrdinalIgnoreCase);

        var obtido = await (await http.GetAsync($"/api/clientes/{id}")).JsonAsync();
        Assert.Equal(documento, obtido.GetProperty("documento").GetString());
        Assert.Equal("Cpf", obtido.GetProperty("tipoDocumento").GetString());

        var consultado = await http.PostAsJsonAsync("/api/clientes/consulta", new { documento });
        Assert.Equal(id, (await consultado.JsonAsync()).GetProperty("id").GetGuid());

        var lista = await (await http.GetAsync("/api/clientes?tamanho=100")).JsonAsync();
        Assert.True(lista.GetProperty("total").GetInt32() >= 1);

        var atualizado = await http.PutAsJsonAsync($"/api/clientes/{id}",
            new { nome = "Novo Nome", email = "novo@exemplo.com", telefone = "11888880000" });
        Assert.Equal(HttpStatusCode.OK, atualizado.StatusCode);
        var relido = await (await http.GetAsync($"/api/clientes/{id}")).JsonAsync();
        Assert.Equal("Novo Nome", relido.GetProperty("nome").GetString());

        Assert.Equal(HttpStatusCode.NoContent, (await http.DeleteAsync($"/api/clientes/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await http.GetAsync($"/api/clientes/{id}")).StatusCode);
    }

    [Fact]
    public async Task Ciclo_completo_de_veiculo()
    {
        var http = await api.CriarClienteAdminAsync();
        var clienteId = await http.CriarAsync("/api/clientes", Dados.Cliente());
        var placa = Dados.Placa();

        var id = await http.CriarAsync("/api/veiculos", Veiculo(clienteId, placa.ToLowerInvariant()));
        var obtido = await (await http.GetAsync($"/api/veiculos/{id}")).JsonAsync();
        Assert.Equal(placa, obtido.GetProperty("placa").GetString());

        var doCliente = await (await http.GetAsync($"/api/veiculos?clienteId={clienteId}")).JsonAsync();
        Assert.Equal(1, doCliente.GetProperty("total").GetInt32());

        var atualizado = await http.PutAsJsonAsync($"/api/veiculos/{id}",
            new { marca = "VW", modelo = "Gol", ano = 2021 });
        Assert.Equal("Gol", (await atualizado.JsonAsync()).GetProperty("modelo").GetString());

        Assert.Equal(HttpStatusCode.NoContent, (await http.DeleteAsync($"/api/veiculos/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await http.GetAsync($"/api/veiculos/{id}")).StatusCode);
    }

    [Fact]
    public async Task Conflitos_e_dados_invalidos()
    {
        var http = await api.CriarClienteAdminAsync();
        var documento = Dados.Cpf();
        var clienteId = await http.CriarAsync("/api/clientes", Dados.Cliente(documento));
        var placa = Dados.Placa();
        await http.CriarAsync("/api/veiculos", Veiculo(clienteId, placa));

        var invalido = await http.PostAsJsonAsync("/api/clientes", Dados.Cliente("111.111.111-11"));
        Assert.Equal(HttpStatusCode.BadRequest, invalido.StatusCode);

        var mascarado = $"{documento[..3]}.{documento[3..6]}.{documento[6..9]}-{documento[9..]}";
        var repetido = await http.PostAsJsonAsync("/api/clientes", Dados.Cliente(mascarado));
        Assert.Equal(HttpStatusCode.Conflict, repetido.StatusCode);

        var placaRepetida = await http.PostAsJsonAsync("/api/veiculos", Veiculo(clienteId, placa));
        Assert.Equal(HttpStatusCode.Conflict, placaRepetida.StatusCode);

        var comVeiculo = await http.DeleteAsync($"/api/clientes/{clienteId}");
        Assert.Equal(HttpStatusCode.Conflict, comVeiculo.StatusCode);
        Assert.Equal(HttpStatusCode.OK, (await http.GetAsync($"/api/clientes/{clienteId}")).StatusCode);
    }

    [Theory]
    [InlineData("/api/clientes", "{}")]
    [InlineData("/api/veiculos", "{}")]
    [InlineData("/api/clientes/consulta", "{}")]
    [InlineData("/api/clientes", "null")]
    [InlineData("/api/veiculos", "{\"ano\":99999999999}")]
    public async Task Corpo_incompleto_retorna_400(string rota, string json)
    {
        var http = await api.CriarClienteAdminAsync();

        var resposta = await http.PostAsync(rota, new StringContent(json, Encoding.UTF8, "application/json"));

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
    }

    [Theory]
    [InlineData("/api/clientes?tamanho=101")]
    [InlineData("/api/clientes?pagina=0")]
    [InlineData("/api/veiculos?pagina=abc")]
    public async Task Paginacao_invalida_retorna_400(string rota)
    {
        var http = await api.CriarClienteAdminAsync();
        Assert.Equal(HttpStatusCode.BadRequest, (await http.GetAsync(rota)).StatusCode);
    }

    [Theory]
    [InlineData("/api/clientes")]
    [InlineData("/api/veiculos")]
    public async Task Sem_token_retorna_401(string rota) =>
        Assert.Equal(HttpStatusCode.Unauthorized, (await api.CreateClient().GetAsync(rota)).StatusCode);

    private static object Veiculo(Guid clienteId, string placa) =>
        new { clienteId, placa, marca = "Fiat", modelo = "Uno", ano = 2020 };
}
