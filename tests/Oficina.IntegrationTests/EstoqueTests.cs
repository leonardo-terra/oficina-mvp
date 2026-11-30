using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Oficina.Infrastructure.Persistencia;
using Oficina.IntegrationTests.Infra;

namespace Oficina.IntegrationTests;

[Collection(ColecaoApi.Nome)]
public class EstoqueTests(OficinaApiFactory api)
{
    [Fact]
    public async Task Ciclo_completo_com_entrada_ajuste_e_historico()
    {
        var http = await api.CriarClienteAdminAsync();
        var id = await http.CriarAsync("/api/itens-estoque", Item(saldo: 3));

        var entrada = await http.PostAsJsonAsync($"/api/itens-estoque/{id}/entradas", new { quantidade = 4 });
        Assert.Equal(7, (await entrada.JsonAsync()).GetProperty("saldo").GetInt32());
        var ajuste = await http.PostAsJsonAsync(
            $"/api/itens-estoque/{id}/ajustes", new { novoSaldo = 2, motivo = "inventário" });
        Assert.Equal(2, (await ajuste.JsonAsync()).GetProperty("saldo").GetInt32());

        var atualizado = await http.PutAsJsonAsync(
            $"/api/itens-estoque/{id}", new { nome = "Filtro novo", tipo = "Insumo", preco = 40m });
        Assert.Equal(HttpStatusCode.OK, atualizado.StatusCode);
        var relido = await (await http.GetAsync($"/api/itens-estoque/{id}")).JsonAsync();
        Assert.Equal(2, relido.GetProperty("saldo").GetInt32());
        Assert.Equal("Insumo", relido.GetProperty("tipo").GetString());

        var historico = await (await http.GetAsync($"/api/itens-estoque/{id}/movimentacoes")).JsonAsync();
        var saldos = historico.GetProperty("itens").EnumerateArray()
            .Select(m => m.GetProperty("saldoResultante").GetInt32());
        Assert.Equal([3, 7, 2], saldos);

        var lista = await (await http.GetAsync("/api/itens-estoque?tamanho=100")).JsonAsync();
        Assert.True(lista.GetProperty("total").GetInt32() >= 1);

        Assert.Equal(HttpStatusCode.NoContent, (await http.DeleteAsync($"/api/itens-estoque/{id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await http.GetAsync($"/api/itens-estoque/{id}")).StatusCode);
    }

    [Fact]
    public async Task Conflitos_e_entradas_invalidas()
    {
        var http = await api.CriarClienteAdminAsync();
        var codigo = "P-" + Dados.Sufixo();
        var id = await http.CriarAsync("/api/itens-estoque", Item(codigo));

        var repetido = await http.PostAsJsonAsync("/api/itens-estoque", Item(codigo.ToUpperInvariant()));
        var tipoNumerico = await http.PostAsJsonAsync(
            "/api/itens-estoque", new { codigo = codigo + "x", nome = "x", tipo = 0, preco = 1m });
        var zero = await http.PostAsJsonAsync($"/api/itens-estoque/{id}/entradas", new { quantidade = 0 });
        var enorme = await http.PostAsJsonAsync($"/api/itens-estoque/{id}/entradas", new { quantidade = 1001 });
        var semMotivo = await http.PostAsJsonAsync($"/api/itens-estoque/{id}/ajustes", new { novoSaldo = 1 });

        Assert.Equal(HttpStatusCode.Conflict, repetido.StatusCode);
        Assert.All(new[] { tipoNumerico, zero, enorme, semMotivo },
            r => Assert.Equal(HttpStatusCode.BadRequest, r.StatusCode));
    }

    [Fact]
    public async Task Entradas_concorrentes_nao_se_sobrescrevem()
    {
        var http = await api.CriarClienteAdminAsync();
        var id = await http.CriarAsync("/api/itens-estoque", Item(saldo: 5));
        using var escopoA = api.Services.CreateScope();
        using var escopoB = api.Services.CreateScope();
        var bancoA = escopoA.ServiceProvider.GetRequiredService<OficinaDbContext>();
        var bancoB = escopoB.ServiceProvider.GetRequiredService<OficinaDbContext>();
        var itemA = await bancoA.ItensEstoque.SingleAsync(i => i.Id == id);
        var itemB = await bancoB.ItensEstoque.SingleAsync(i => i.Id == id);

        itemA.RegistrarEntrada(1, DateTimeOffset.UtcNow);
        itemB.RegistrarEntrada(2, DateTimeOffset.UtcNow);
        await bancoA.SaveChangesAsync();

        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => bancoB.SaveChangesAsync());
        var relido = await (await http.GetAsync($"/api/itens-estoque/{id}")).JsonAsync();
        Assert.Equal(6, relido.GetProperty("saldo").GetInt32());
    }

    [Fact]
    public async Task Item_com_saida_nao_pode_ser_excluido()
    {
        var http = await api.CriarClienteAdminAsync();
        var id = await http.CriarAsync("/api/itens-estoque", Item(saldo: 5));
        using (var escopo = api.Services.CreateScope())
        {
            var banco = escopo.ServiceProvider.GetRequiredService<OficinaDbContext>();
            var item = await banco.ItensEstoque.SingleAsync(i => i.Id == id);
            item.Baixar(1, Guid.NewGuid(), DateTimeOffset.UtcNow);
            await banco.SaveChangesAsync();
        }

        Assert.Equal(HttpStatusCode.Conflict, (await http.DeleteAsync($"/api/itens-estoque/{id}")).StatusCode);
    }

    private static object Item(string? codigo = null, int saldo = 0) => new
    {
        codigo = codigo ?? "P-" + Dados.Sufixo(),
        nome = "Filtro de óleo",
        tipo = "Peca",
        preco = 35.50m,
        saldoInicial = saldo,
    };
}
