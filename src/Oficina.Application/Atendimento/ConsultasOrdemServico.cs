using Oficina.Application.Cadastro;
using Oficina.Application.Comum;
using Oficina.Domain.Atendimento;
using Oficina.Domain.Comum;

namespace Oficina.Application.Atendimento;

public sealed record OrdemServicoResumoDto(
    Guid Id, StatusOrdemServico Status, string Cliente, string Placa, DateTimeOffset CriadaEm, decimal? Total);

public sealed record ClienteResumoDto(Guid Id, string Nome, string DocumentoMascarado);

public sealed record HistoricoDto(StatusOrdemServico Status, DateTimeOffset OcorridoEm);

public sealed record OrcamentoDetalheDto(
    OrcamentoDto Orcamento, DateTimeOffset GeradoEm, DateTimeOffset? DecididoEm, string? MotivoRejeicao);

public sealed record OrdemServicoDetalheDto(
    Guid Id,
    StatusOrdemServico Status,
    string CodigoAcompanhamento,
    ClienteResumoDto Cliente,
    VeiculoDto Veiculo,
    IReadOnlyList<LinhaDto> Servicos,
    IReadOnlyList<LinhaDto> Pecas,
    IReadOnlyList<OrcamentoDto> Orcamentos,
    IReadOnlyList<HistoricoDto> Historico,
    DateTimeOffset CriadaEm,
    DateTimeOffset? InicioExecucaoEm,
    DateTimeOffset? FinalizadaEm,
    DateTimeOffset? EntregueEm);

public sealed record ExecucaoDto(DateTimeOffset InicioEm, DateTimeOffset FimEm);

public sealed record TempoMedioDto(int QuantidadeOs, double? MediaMinutos);

/// <summary>Porta de leitura: projeções que não precisam carregar agregados para alteração.</summary>
public interface IConsultaOrdemServico
{
    Task<Pagina<OrdemServicoResumoDto>> ListarAsync(
        StatusOrdemServico? status, int pagina, int tamanho, CancellationToken ct);

    Task<OrdemServicoDetalheDto?> DetalharAsync(Guid id, CancellationToken ct);

    /// <summary>Início e fim das OS que passaram por execução e foram finalizadas.</summary>
    Task<IReadOnlyList<ExecucaoDto>> ListarExecucoesAsync(
        Guid? servicoId, DateTimeOffset? de, DateTimeOffset? ate, CancellationToken ct);
}

public sealed class ConsultasOrdemServico(IConsultaOrdemServico consulta)
{
    public Task<Pagina<OrdemServicoResumoDto>> ListarAsync(
        string? status, int pagina, int tamanho, CancellationToken ct)
    {
        Paginacao.Validar(pagina, tamanho);
        return consulta.ListarAsync(InterpretarStatus(status), pagina, tamanho, ct);
    }

    public async Task<OrdemServicoDetalheDto> DetalharAsync(Guid id, CancellationToken ct) =>
        await consulta.DetalharAsync(id, ct) ?? throw new NaoEncontradoException("Ordem de serviço não encontrada.");

    /// <summary>Média entre a aprovação e a finalização. O período filtra pela finalização.</summary>
    public async Task<TempoMedioDto> TempoMedioAsync(
        Guid? servicoId, DateTimeOffset? de, DateTimeOffset? ate, CancellationToken ct)
    {
        if (de > ate)
            throw new DadoInvalidoException("O início do período deve ser anterior ao fim.");

        // O PostgreSQL só aceita parâmetros timestamptz em UTC.
        var execucoes = await consulta.ListarExecucoesAsync(
            servicoId, de?.ToUniversalTime(), ate?.ToUniversalTime(), ct);

        return new TempoMedioDto(
            execucoes.Count,
            execucoes.Count == 0
                ? null
                : Math.Round(execucoes.Average(e => (e.FimEm - e.InicioEm).TotalMinutes), 2));
    }

    private static StatusOrdemServico? InterpretarStatus(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            return null;

        // Só nomes: Enum.TryParse também aceitaria números e listas separadas por vírgula.
        var nome = Enum.GetNames<StatusOrdemServico>()
            .FirstOrDefault(n => n.Equals(texto, StringComparison.OrdinalIgnoreCase));

        return nome is null
            ? throw new DadoInvalidoException(
                $"Status inválido. Use um de: {string.Join(", ", Enum.GetNames<StatusOrdemServico>())}.")
            : Enum.Parse<StatusOrdemServico>(nome);
    }
}
