using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Oficina.Application.Atendimento;
using Oficina.IntegrationTests.Infra;
using static Oficina.IntegrationTests.Infra.Atalhos;

namespace Oficina.IntegrationTests;

[Collection(ColecaoApi.Nome)]
public class FluxoCompletoOsTests(OficinaApiFactory api)
{
    [Fact]
    public async Task Da_abertura_a_entrega()
    {
        var http = await api.CriarClienteAdminAsync();
        var cliente = api.CreateClient();
        var servico = await http.NovoServicoAsync(120m);
        var peca = await http.NovaPecaAsync(saldo: 5, preco: 35.50m);

        var os = await http.AbrirOsAsync([Item(servico)]);
        await Status(cliente, os, "Recebida");

        await http.AcaoAsync(os.Id, "diagnostico");
        await Status(cliente, os, "Em diagnóstico");
        await (await http.PostAsJsonAsync($"/api/ordens-servico/{os.Id}/pecas", Item(peca, 2)))
            .EsperarAsync(HttpStatusCode.OK);

        var orcamento = await (await http.AcaoAsync(os.Id, "orcamento")).JsonAsync();
        Assert.Equal(191.00m, orcamento.GetProperty("total").GetDecimal());
        var consulta = await cliente.AcompanharAsync(os);
        Assert.Equal("Aguardando aprovação", consulta.GetProperty("status").GetString());
        Assert.Equal(191.00m, consulta.GetProperty("orcamento").GetProperty("total").GetDecimal());
        Assert.Equal(5, await http.SaldoAsync(peca));

        await (await cliente.AprovarAsync(os)).EsperarAsync(HttpStatusCode.OK);
        await Status(cliente, os, "Em execução");
        Assert.Equal(3, await http.SaldoAsync(peca));
        var saida = Assert.Single(await http.SaidasAsync(peca));
        Assert.Equal(os.Id, saida.GetProperty("ordemServicoId").GetGuid());

        await http.AcaoAsync(os.Id, "finalizacao");
        await Status(cliente, os, "Finalizada");
        await http.AcaoAsync(os.Id, "entrega");
        await Status(cliente, os, "Entregue");

        var final = await cliente.AcompanharAsync(os);
        Assert.Equal(6, final.GetProperty("historico").GetArrayLength());
    }

    [Fact]
    public async Task Rejeicao_revisao_e_novo_orcamento()
    {
        var http = await api.CriarClienteAdminAsync();
        var cliente = api.CreateClient();
        var servico = await http.NovoServicoAsync(100m);
        var peca = await http.NovaPecaAsync(saldo: 1, preco: 50m);
        var os = await http.AbrirOsAguardandoAsync([Item(servico)], [Item(peca)]);

        var rejeicao = await cliente.PostAsJsonAsync(
            $"/api/acompanhamento/{os.Codigo}/orcamento/rejeicao",
            new { documento = os.Documento, motivo = "Sem a peça" });

        await rejeicao.EsperarAsync(HttpStatusCode.OK);
        await Status(cliente, os, "Em diagnóstico");
        Assert.Equal(1, await http.SaldoAsync(peca));
        await (await http.DeleteAsync($"/api/ordens-servico/{os.Id}/pecas/{peca}")).EsperarAsync(HttpStatusCode.OK);
        var novo = await (await http.AcaoAsync(os.Id, "orcamento")).JsonAsync();
        Assert.Equal(2, novo.GetProperty("numero").GetInt32());
        Assert.Equal(100m, novo.GetProperty("total").GetDecimal());
        await (await cliente.AprovarAsync(os)).EsperarAsync(HttpStatusCode.OK);
        Assert.Equal(1, await http.SaldoAsync(peca));
    }

    [Fact]
    public async Task Encerramento_sem_execucao()
    {
        var http = await api.CriarClienteAdminAsync();
        var cliente = api.CreateClient();
        var os = await http.AbrirOsAguardandoAsync([Item(await http.NovoServicoAsync())]);
        await http.AcaoAsync(os.Id, "encerramento-sem-execucao", HttpStatusCode.Conflict);

        await (await cliente.PostAsJsonAsync(
                $"/api/acompanhamento/{os.Codigo}/orcamento/rejeicao", new { documento = os.Documento }))
            .EsperarAsync(HttpStatusCode.OK);
        await http.AcaoAsync(os.Id, "encerramento-sem-execucao");
        await http.AcaoAsync(os.Id, "entrega");

        await Status(cliente, os, "Entregue");
    }

    [Fact]
    public async Task Transicoes_fora_de_ordem_retornam_409()
    {
        var http = await api.CriarClienteAdminAsync();
        var os = await http.AbrirOsAsync();

        await http.AcaoAsync(os.Id, "finalizacao", HttpStatusCode.Conflict);
        await http.AcaoAsync(os.Id, "entrega", HttpStatusCode.Conflict);
        await http.AcaoAsync(os.Id, "orcamento", HttpStatusCode.Conflict);
        await (await api.CreateClient().AprovarAsync(os)).EsperarAsync(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Falha_no_notificador_nao_desfaz_o_orcamento()
    {
        var notificador = new NotificadorQuebrado();
        using var comFalha = api.WithWebHostBuilder(b => b.ConfigureTestServices(
            servicos => servicos.AddSingleton<INotificadorCliente>(notificador)));
        var http = await api.CriarClienteAdminAsync(comFalha);
        var os = await http.AbrirOsAsync([Item(await http.NovoServicoAsync())]);
        await http.AcaoAsync(os.Id, "diagnostico");

        await http.AcaoAsync(os.Id, "orcamento");

        Assert.Equal([os.Id], notificador.Tentativas);
        await Status(comFalha.CreateClient(), os, "Aguardando aprovação");
    }

    private static async Task Status(HttpClient anonimo, OsAberta os, string esperado) =>
        Assert.Equal(esperado, (await anonimo.AcompanharAsync(os)).GetProperty("status").GetString());

    private sealed class NotificadorQuebrado : INotificadorCliente
    {
        public List<Guid> Tentativas { get; } = [];

        public Task OrcamentoDisponivelAsync(Guid ordemServicoId, CancellationToken ct)
        {
            Tentativas.Add(ordemServicoId);
            throw new InvalidOperationException("Provedor de mensagens indisponível.");
        }
    }
}
