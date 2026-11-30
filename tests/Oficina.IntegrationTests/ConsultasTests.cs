using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Oficina.IntegrationTests.Infra;
using static Oficina.IntegrationTests.Infra.Atalhos;

namespace Oficina.IntegrationTests;

[Collection(ColecaoApi.Nome)]
public class ConsultasTests(OficinaApiFactory api)
{
    [Fact]
    public async Task Tempo_medio_considera_apenas_os_executadas_do_servico()
    {
        var relogio = new RelogioAjustavel();
        using var host = api.WithWebHostBuilder(b => b.ConfigureTestServices(
            servicos => servicos.AddSingleton<TimeProvider>(relogio)));
        var http = await api.CriarClienteAdminAsync(host);
        var cliente = host.CreateClient();
        var servico = await http.NovoServicoAsync();

        foreach (var minutos in new[] { 60, 120 })
        {
            var os = await http.AbrirOsAguardandoAsync([Item(servico)]);
            await (await cliente.AprovarAsync(os)).EsperarAsync(HttpStatusCode.OK);
            relogio.Avancar(TimeSpan.FromMinutes(minutos));
            await http.AcaoAsync(os.Id, "finalizacao");
        }

        // Ainda em execução: não conta.
        var emAndamento = await http.AbrirOsAguardandoAsync([Item(servico)]);
        await (await cliente.AprovarAsync(emAndamento)).EsperarAsync(HttpStatusCode.OK);

        // Encerrada sem execução: não conta.
        var recusada = await http.AbrirOsAguardandoAsync([Item(servico)]);
        await (await cliente.PostAsJsonAsync(
                $"/api/acompanhamento/{recusada.Codigo}/orcamento/rejeicao",
                new { documento = recusada.Documento }))
            .EsperarAsync(HttpStatusCode.OK);
        await http.AcaoAsync(recusada.Id, "encerramento-sem-execucao");

        var todas = await Metrica(http, $"servicoId={servico}");
        Assert.Equal(2, todas.GetProperty("quantidadeOs").GetInt32());
        Assert.Equal(90d, todas.GetProperty("mediaMinutos").GetDouble(), 1);

        // Período com fuso diferente de UTC: só a segunda finalização fica depois do corte.
        var corte = Uri.EscapeDataString(
            relogio.GetUtcNow().AddMinutes(-30).ToOffset(TimeSpan.FromHours(-3)).ToString("O"));
        var recentes = await Metrica(http, $"servicoId={servico}&de={corte}");
        Assert.Equal(1, recentes.GetProperty("quantidadeOs").GetInt32());
        Assert.Equal(120d, recentes.GetProperty("mediaMinutos").GetDouble(), 1);

        var antigas = await Metrica(http, $"servicoId={servico}&ate=2000-01-01");
        Assert.Equal(0, antigas.GetProperty("quantidadeOs").GetInt32());
        Assert.Equal(JsonValueKind.Null, antigas.GetProperty("mediaMinutos").ValueKind);
    }

    [Fact]
    public async Task Listagem_filtra_por_status_e_pagina_da_mais_antiga_para_a_mais_nova()
    {
        var http = await api.CriarClienteAdminAsync();
        var primeira = await http.AbrirOsAsync();
        var segunda = await http.AbrirOsAsync();
        await http.AcaoAsync(segunda.Id, "diagnostico");

        var diagnostico = await Listar(http, "status=EmDiagnostico&tamanho=100");
        Assert.All(diagnostico, o => Assert.Equal("EmDiagnostico", o.GetProperty("status").GetString()));

        var todas = new List<JsonElement>();
        for (var pagina = 1; todas.All(o => o.GetProperty("id").GetGuid() != segunda.Id); pagina++)
            todas.AddRange(await Listar(http, $"pagina={pagina}&tamanho=100"));

        var ids = todas.Select(o => o.GetProperty("id").GetGuid()).ToList();
        Assert.True(ids.IndexOf(primeira.Id) < ids.IndexOf(segunda.Id));
        var datas = todas.Select(o => o.GetProperty("criadaEm").GetDateTimeOffset()).ToList();
        Assert.Equal(datas.Order(), datas);
        Assert.Single(await Listar(http, "tamanho=1"));
    }

    [Fact]
    public async Task Detalhe_traz_cliente_mascarado_veiculo_itens_orcamentos_e_historico()
    {
        var http = await api.CriarClienteAdminAsync();
        var servico = await http.NovoServicoAsync(100m);
        var peca = await http.NovaPecaAsync(saldo: 3, preco: 10m);
        var os = await http.AbrirOsAguardandoAsync([Item(servico)], [Item(peca, 2)]);

        var resposta = await http.GetAsync($"/api/ordens-servico/{os.Id}");
        await resposta.EsperarAsync(HttpStatusCode.OK);
        var corpo = await resposta.Content.ReadAsStringAsync();
        var detalhe = await resposta.JsonAsync();

        Assert.DoesNotContain(os.Documento, corpo);
        Assert.EndsWith(os.Documento[^4..], detalhe.GetProperty("cliente").GetProperty("documentoMascarado").GetString());
        Assert.Equal(os.Placa, detalhe.GetProperty("veiculo").GetProperty("placa").GetString());
        Assert.Single(detalhe.GetProperty("servicos").EnumerateArray());
        Assert.Single(detalhe.GetProperty("pecas").EnumerateArray());
        Assert.Equal(120m, detalhe.GetProperty("orcamentos")[0].GetProperty("total").GetDecimal());
        Assert.Equal(3, detalhe.GetProperty("historico").GetArrayLength());
    }

    [Fact]
    public async Task Detalhe_registra_quando_e_por_que_o_orcamento_foi_rejeitado()
    {
        var http = await api.CriarClienteAdminAsync();
        var os = await http.AbrirOsAguardandoAsync([Item(await http.NovoServicoAsync())]);
        await (await api.CreateClient().PostAsJsonAsync(
                $"/api/acompanhamento/{os.Codigo}/orcamento/rejeicao",
                new { documento = os.Documento, motivo = "Muito caro" }))
            .EsperarAsync(HttpStatusCode.OK);

        var detalhe = await (await http.GetAsync($"/api/ordens-servico/{os.Id}")).JsonAsync();

        var orcamento = detalhe.GetProperty("orcamentos")[0];
        Assert.Equal("Rejeitado", orcamento.GetProperty("situacao").GetString());
        Assert.Equal("Muito caro", orcamento.GetProperty("motivoRejeicao").GetString());
        Assert.True(
            orcamento.GetProperty("decididoEm").GetDateTimeOffset()
                >= orcamento.GetProperty("geradoEm").GetDateTimeOffset());
    }

    [Theory]
    [InlineData("/api/ordens-servico?status=Cancelada", HttpStatusCode.BadRequest)]
    [InlineData("/api/ordens-servico?status=99", HttpStatusCode.BadRequest)]
    [InlineData("/api/ordens-servico?tamanho=101", HttpStatusCode.BadRequest)]
    [InlineData("/api/metricas/tempo-medio-execucao?de=2026-12-02&ate=2026-12-01", HttpStatusCode.BadRequest)]
    [InlineData("/api/metricas/tempo-medio-execucao?de=ontem", HttpStatusCode.BadRequest)]
    [InlineData("/api/ordens-servico/00000000-0000-0000-0000-000000000001", HttpStatusCode.NotFound)]
    public async Task Consultas_invalidas(string rota, HttpStatusCode esperado)
    {
        var http = await api.CriarClienteAdminAsync();
        await (await http.GetAsync(rota)).EsperarAsync(esperado);
    }

    [Theory]
    [InlineData("/api/ordens-servico")]
    [InlineData("/api/metricas/tempo-medio-execucao")]
    public async Task Sem_token_retorna_401(string rota) =>
        Assert.Equal(HttpStatusCode.Unauthorized, (await api.CreateClient().GetAsync(rota)).StatusCode);

    private static async Task<JsonElement> Metrica(HttpClient http, string filtro)
    {
        var resposta = await http.GetAsync($"/api/metricas/tempo-medio-execucao?{filtro}");
        await resposta.EsperarAsync(HttpStatusCode.OK);
        return await resposta.JsonAsync();
    }

    private static async Task<JsonElement[]> Listar(HttpClient http, string filtro)
    {
        var resposta = await http.GetAsync($"/api/ordens-servico?{filtro}");
        await resposta.EsperarAsync(HttpStatusCode.OK);
        return [.. (await resposta.JsonAsync()).GetProperty("itens").EnumerateArray()];
    }

    /// <summary>Relógio real com um deslocamento que o teste avança.</summary>
    private sealed class RelogioAjustavel : TimeProvider
    {
        private TimeSpan _avanco;

        public void Avancar(TimeSpan quanto) => _avanco += quanto;

        public override DateTimeOffset GetUtcNow() => base.GetUtcNow() + _avanco;
    }
}
