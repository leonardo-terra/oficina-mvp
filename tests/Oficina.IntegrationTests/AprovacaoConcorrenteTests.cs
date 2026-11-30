using System.Net;
using System.Net.Http.Json;
using Oficina.IntegrationTests.Infra;
using static Oficina.IntegrationTests.Infra.Atalhos;

namespace Oficina.IntegrationTests;

[Collection(ColecaoApi.Nome)]
public class AprovacaoConcorrenteTests(OficinaApiFactory api)
{
    [Fact]
    public async Task Sem_saldo_a_aprovacao_retorna_409_e_nada_muda()
    {
        var http = await api.CriarClienteAdminAsync();
        var cliente = api.CreateClient();
        var disponivel = await http.NovaPecaAsync(saldo: 5);
        var esgotada = await http.NovaPecaAsync(saldo: 0);
        var os = await http.AbrirOsAguardandoAsync(pecas: [Item(disponivel), Item(esgotada)]);

        await (await cliente.AprovarAsync(os)).EsperarAsync(HttpStatusCode.Conflict);

        Assert.Equal(
            "Aguardando aprovação", (await cliente.AcompanharAsync(os)).GetProperty("status").GetString());
        Assert.Equal(5, await http.SaldoAsync(disponivel));
        Assert.Equal(0, await http.SaldoAsync(esgotada));
        Assert.Empty(await http.SaidasAsync(disponivel));
        Assert.Empty(await http.SaidasAsync(esgotada));
    }

    [Fact]
    public async Task Aprovar_duas_vezes_retorna_409_e_baixa_uma_vez()
    {
        var http = await api.CriarClienteAdminAsync();
        var cliente = api.CreateClient();
        var peca = await http.NovaPecaAsync(saldo: 5);
        var os = await http.AbrirOsAguardandoAsync(pecas: [Item(peca, 2)]);

        await (await cliente.AprovarAsync(os)).EsperarAsync(HttpStatusCode.OK);
        await (await cliente.AprovarAsync(os)).EsperarAsync(HttpStatusCode.Conflict);

        Assert.Equal(3, await http.SaldoAsync(peca));
        Assert.Single(await http.SaidasAsync(peca));
    }

    [Fact]
    public async Task Aprovacoes_simultaneas_da_mesma_os_baixam_uma_vez()
    {
        var sobreposicao = new GravacaoSobreposta();
        using var host = sobreposicao.Aplicar(api);
        var http = await api.CriarClienteAdminAsync(host);
        var cliente = host.CreateClient();
        var peca = await http.NovaPecaAsync(saldo: 10);
        var os = await http.AbrirOsAguardandoAsync(pecas: [Item(peca)]);
        sobreposicao.Armar();

        var respostas = await Task.WhenAll(cliente.AprovarAsync(os), cliente.AprovarAsync(os));

        Assert.Equal([HttpStatusCode.OK, HttpStatusCode.Conflict], respostas.Select(r => r.StatusCode).Order());
        Assert.Equal(9, await http.SaldoAsync(peca));
        Assert.Single(await http.SaidasAsync(peca));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    public async Task Duas_os_aprovadas_ao_mesmo_tempo_nao_se_sobrescrevem(int saldo)
    {
        var sobreposicao = new GravacaoSobreposta();
        using var host = sobreposicao.Aplicar(api);
        var http = await api.CriarClienteAdminAsync(host);
        var cliente = host.CreateClient();
        var peca = await http.NovaPecaAsync(saldo);
        var primeira = await http.AbrirOsAguardandoAsync(pecas: [Item(peca)]);
        var segunda = await http.AbrirOsAguardandoAsync(pecas: [Item(peca)]);
        sobreposicao.Armar();

        var respostas = await Task.WhenAll(cliente.AprovarAsync(primeira), cliente.AprovarAsync(segunda));

        // Quem leu o saldo antigo perde, mesmo havendo peça para as duas: basta tentar de novo.
        Assert.Equal([HttpStatusCode.OK, HttpStatusCode.Conflict], respostas.Select(r => r.StatusCode).Order());
        Assert.Equal(saldo - 1, await http.SaldoAsync(peca));
        Assert.Single(await http.SaidasAsync(peca));
    }

    [Fact]
    public async Task Peca_incluida_em_duas_linhas_confere_o_total()
    {
        var http = await api.CriarClienteAdminAsync();
        var peca = await http.NovaPecaAsync(saldo: 3);
        var os = await http.AbrirOsAguardandoAsync(pecas: [Item(peca, 2), Item(peca, 2)]);

        await (await api.CreateClient().AprovarAsync(os)).EsperarAsync(HttpStatusCode.Conflict);

        Assert.Equal(3, await http.SaldoAsync(peca));
    }

    [Fact]
    public async Task Orcamento_publico_nao_muda_quando_o_preco_muda()
    {
        var http = await api.CriarClienteAdminAsync();
        var servico = await http.NovoServicoAsync(100m);
        var os = await http.AbrirOsAguardandoAsync([Item(servico)]);

        await (await http.PutAsJsonAsync(
                $"/api/servicos/{servico}", new { nome = "Reajustado " + Dados.Sufixo(), preco = 999m }))
            .EsperarAsync(HttpStatusCode.OK);

        var consulta = await api.CreateClient().AcompanharAsync(os);
        Assert.Equal(100m, consulta.GetProperty("orcamento").GetProperty("total").GetDecimal());
    }
}
