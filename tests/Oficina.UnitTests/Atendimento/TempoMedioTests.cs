using Oficina.Application.Atendimento;
using Oficina.Application.Comum;
using Oficina.Domain.Atendimento;
using Oficina.Domain.Comum;
using static Oficina.UnitTests.Atendimento.Cenarios;

namespace Oficina.UnitTests.Atendimento;

public class TempoMedioTests
{
    private readonly ConsultaFalsa _consulta = new();

    private ConsultasOrdemServico Consultas => new(_consulta);

    [Fact]
    public async Task Media_de_60_e_120_minutos_e_90()
    {
        _consulta.Execucoes.Add(new(Agora, Agora.AddMinutes(60)));
        _consulta.Execucoes.Add(new(Agora, Agora.AddMinutes(120)));

        var resultado = await Consultas.TempoMedioAsync(null, null, null, default);

        Assert.Equal(2, resultado.QuantidadeOs);
        Assert.Equal(90d, resultado.MediaMinutos);
    }

    [Fact]
    public async Task Sem_execucoes_a_media_e_nula()
    {
        var resultado = await Consultas.TempoMedioAsync(null, null, null, default);

        Assert.Equal(0, resultado.QuantidadeOs);
        Assert.Null(resultado.MediaMinutos);
    }

    [Fact]
    public async Task Periodo_invertido_gera_dado_invalido() =>
        await Assert.ThrowsAsync<DadoInvalidoException>(
            () => Consultas.TempoMedioAsync(null, Agora, Agora.AddSeconds(-1), default));

    [Fact]
    public async Task Periodo_com_fuso_e_convertido_para_utc()
    {
        var de = new DateTimeOffset(2026, 12, 1, 9, 0, 0, TimeSpan.FromHours(-3));

        await Consultas.TempoMedioAsync(null, de, null, default);

        Assert.Equal(TimeSpan.Zero, _consulta.De!.Value.Offset);
        Assert.Equal(de, _consulta.De);
    }

    [Theory]
    [InlineData("emexecucao", StatusOrdemServico.EmExecucao)]
    [InlineData("Recebida", StatusOrdemServico.Recebida)]
    [InlineData(null, null)]
    [InlineData("", null)]
    public async Task Filtro_de_status_aceita_o_nome(string? texto, StatusOrdemServico? esperado)
    {
        await Consultas.ListarAsync(texto, 1, 20, default);

        Assert.Equal(esperado, _consulta.Status);
    }

    [Theory]
    [InlineData("Cancelada")]
    [InlineData("1")]
    [InlineData("99")]
    [InlineData("Recebida,Entregue")]
    public async Task Status_desconhecido_gera_dado_invalido(string texto) =>
        await Assert.ThrowsAsync<DadoInvalidoException>(() => Consultas.ListarAsync(texto, 1, 20, default));

    [Fact]
    public async Task Paginacao_invalida_e_detalhe_inexistente()
    {
        await Assert.ThrowsAsync<DadoInvalidoException>(() => Consultas.ListarAsync(null, 0, 20, default));
        await Assert.ThrowsAsync<NaoEncontradoException>(() => Consultas.DetalharAsync(Guid.NewGuid(), default));
    }

    private sealed class ConsultaFalsa : IConsultaOrdemServico
    {
        public List<ExecucaoDto> Execucoes { get; } = [];

        public DateTimeOffset? De { get; private set; }

        public StatusOrdemServico? Status { get; private set; }

        public Task<Pagina<OrdemServicoResumoDto>> ListarAsync(
            StatusOrdemServico? status, int pagina, int tamanho, CancellationToken ct)
        {
            Status = status;
            return Task.FromResult(new Pagina<OrdemServicoResumoDto>([], pagina, tamanho, 0));
        }

        public Task<OrdemServicoDetalheDto?> DetalharAsync(Guid id, CancellationToken ct) =>
            Task.FromResult<OrdemServicoDetalheDto?>(null);

        public Task<IReadOnlyList<ExecucaoDto>> ListarExecucoesAsync(
            Guid? servicoId, DateTimeOffset? de, DateTimeOffset? ate, CancellationToken ct)
        {
            De = de;
            return Task.FromResult<IReadOnlyList<ExecucaoDto>>(Execucoes);
        }
    }
}
