using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Oficina.Domain.Atendimento;
using Oficina.Domain.Cadastro;
using Oficina.Infrastructure.Persistencia;
using Oficina.IntegrationTests.Infra;
using static Oficina.IntegrationTests.Infra.Atalhos;

namespace Oficina.IntegrationTests;

[Collection(ColecaoApi.Nome)]
public class CriacaoOrdemServicoTests(OficinaApiFactory api)
{
    [Fact]
    public async Task Abre_os_com_veiculo_novo_e_reaproveita_o_veiculo_depois()
    {
        var http = await api.CriarClienteAdminAsync();
        var servico = await http.NovoServicoAsync();
        var peca = await http.NovaPecaAsync(saldo: 5);

        var os = await http.AbrirOsAsync([Item(servico)], [Item(peca, 2)]);

        var salva = await LerAsync(os.Id);
        Assert.Equal(StatusOrdemServico.Recebida, salva.Status);
        Assert.Equal(2, Assert.Single(salva.Pecas).Quantidade);
        Assert.Single(salva.Servicos);
        var veiculo = await (await http.GetAsync($"/api/veiculos/{salva.VeiculoId}")).JsonAsync();
        Assert.Equal(os.Placa, veiculo.GetProperty("placa").GetString());

        var outra = await http.PostAsJsonAsync(
            "/api/ordens-servico", new { documentoCliente = os.Documento, veiculo = new { placa = os.Placa } });
        await outra.EsperarAsync(HttpStatusCode.Created);
        var segunda = await LerAsync((await outra.JsonAsync()).GetProperty("id").GetGuid());
        Assert.Equal(salva.VeiculoId, segunda.VeiculoId);
    }

    [Fact]
    public async Task Veiculo_de_outro_cliente_e_cliente_inexistente()
    {
        var http = await api.CriarClienteAdminAsync();
        var os = await http.AbrirOsAsync();
        var (_, outroDocumento) = await http.NovoClienteAsync();

        var deOutro = await http.PostAsJsonAsync(
            "/api/ordens-servico", new { documentoCliente = outroDocumento, veiculo = new { placa = os.Placa } });
        var semCliente = await http.PostAsJsonAsync(
            "/api/ordens-servico", new { documentoCliente = Dados.Cpf(), veiculo = new { placa = os.Placa } });

        Assert.Equal(HttpStatusCode.Conflict, deOutro.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, semCliente.StatusCode);
    }

    [Fact]
    public async Task Falha_em_um_item_nao_grava_o_veiculo_novo()
    {
        var http = await api.CriarClienteAdminAsync();
        var (_, documento) = await http.NovoClienteAsync();
        var placa = Dados.Placa();

        var resposta = await http.PostAsJsonAsync("/api/ordens-servico", new
        {
            documentoCliente = documento,
            veiculo = new { placa, marca = "Fiat", modelo = "Uno", ano = 2020 },
            servicos = new[] { Item(Guid.NewGuid()) },
        });

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
        using var escopo = api.Services.CreateScope();
        var banco = escopo.ServiceProvider.GetRequiredService<OficinaDbContext>();
        var procurada = Placa.Criar(placa);
        Assert.False(await banco.Set<Veiculo>().AnyAsync(v => v.Placa == procurada));
    }

    [Fact]
    public async Task Inclusao_e_remocao_em_diagnostico_persistem()
    {
        var http = await api.CriarClienteAdminAsync();
        var servico = await http.NovoServicoAsync();
        var peca = await http.NovaPecaAsync(saldo: 5);
        var os = await http.AbrirOsAsync();
        await http.AcaoAsync(os.Id, "diagnostico");

        await (await http.PostAsJsonAsync($"/api/ordens-servico/{os.Id}/servicos", Item(servico)))
            .EsperarAsync(HttpStatusCode.OK);
        await (await http.PostAsJsonAsync($"/api/ordens-servico/{os.Id}/pecas", Item(peca, 1)))
            .EsperarAsync(HttpStatusCode.OK);
        await (await http.PostAsJsonAsync($"/api/ordens-servico/{os.Id}/pecas", Item(peca, 2)))
            .EsperarAsync(HttpStatusCode.OK);

        var comItens = await LerAsync(os.Id);
        Assert.Equal(3, Assert.Single(comItens.Pecas).Quantidade);
        Assert.Single(comItens.Servicos);
        Assert.Equal(
            [StatusOrdemServico.Recebida, StatusOrdemServico.EmDiagnostico],
            comItens.Historico.Select(h => h.Status));

        await (await http.DeleteAsync($"/api/ordens-servico/{os.Id}/servicos/{servico}"))
            .EsperarAsync(HttpStatusCode.OK);
        await (await http.DeleteAsync($"/api/ordens-servico/{os.Id}/pecas/{peca}"))
            .EsperarAsync(HttpStatusCode.OK);

        var semItens = await LerAsync(os.Id);
        Assert.Empty(semItens.Servicos);
        Assert.Empty(semItens.Pecas);
        await http.AcaoAsync(os.Id, "diagnostico", HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Servico_peca_veiculo_e_cliente_usados_em_os_nao_podem_ser_excluidos()
    {
        var http = await api.CriarClienteAdminAsync();
        var servico = await http.NovoServicoAsync();
        var peca = await http.NovaPecaAsync(saldo: 0);
        var os = await http.AbrirOsAsync([Item(servico)], [Item(peca)]);
        var salva = await LerAsync(os.Id);

        foreach (var rota in new[]
                 {
                     $"/api/servicos/{servico}", $"/api/itens-estoque/{peca}",
                     $"/api/veiculos/{salva.VeiculoId}", $"/api/clientes/{salva.ClienteId}",
                 })
        {
            await (await http.DeleteAsync(rota)).EsperarAsync(HttpStatusCode.Conflict);
        }
    }

    [Theory]
    [InlineData("{}")]
    [InlineData("{\"documentoCliente\":\"529.982.247-25\"}")]
    [InlineData("{\"documentoCliente\":\"529.982.247-25\",\"veiculo\":{}}")]
    [InlineData("{\"documentoCliente\":\"529.982.247-25\",\"veiculo\":{\"placa\":\"ABC1D23\"},\"servicos\":[null]}")]
    public async Task Corpo_mal_formado_retorna_400_ou_404_e_nunca_500(string json)
    {
        var http = await api.CriarClienteAdminAsync();

        var resposta = await http.PostAsync(
            "/api/ordens-servico", new StringContent(json, Encoding.UTF8, "application/json"));

        Assert.Contains(resposta.StatusCode, new[] { HttpStatusCode.BadRequest, HttpStatusCode.NotFound });
    }

    [Fact]
    public async Task Sem_token_retorna_401()
    {
        var resposta = await api.CreateClient().PostAsJsonAsync("/api/ordens-servico", new { });
        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
    }

    private async Task<OrdemServico> LerAsync(Guid id)
    {
        using var escopo = api.Services.CreateScope();
        var banco = escopo.ServiceProvider.GetRequiredService<OficinaDbContext>();
        return await banco.OrdensServico.AsNoTracking()
            .Include(o => o.Servicos).Include(o => o.Pecas).Include(o => o.Historico)
            .SingleAsync(o => o.Id == id);
    }
}
