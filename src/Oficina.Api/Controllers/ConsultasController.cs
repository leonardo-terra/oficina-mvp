using Microsoft.AspNetCore.Mvc;
using Oficina.Application.Atendimento;
using Oficina.Application.Comum;

namespace Oficina.Api.Controllers;

[Route("api/ordens-servico")]
[Tags("Ordens de serviço")]
public sealed class ConsultasOrdemServicoController(ConsultasOrdemServico consultas) : ControllerAdministrativo
{
    /// <summary>Lista as ordens de serviço, da mais antiga para a mais nova, com filtro por status.</summary>
    [HttpGet]
    [ProducesResponseType<Pagina<OrdemServicoResumoDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(
        CancellationToken ct, string? status = null, int pagina = 1, int tamanho = Paginacao.TamanhoPadrao) =>
        Ok(await consultas.ListarAsync(status, pagina, tamanho, ct));

    /// <summary>Detalha uma ordem de serviço. O documento do cliente vem mascarado.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<OrdemServicoDetalheDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Detalhar(Guid id, CancellationToken ct) =>
        Ok(await consultas.DetalharAsync(id, ct));
}

[Route("api/metricas")]
[Tags("Métricas")]
public sealed class MetricasController(ConsultasOrdemServico consultas) : ControllerAdministrativo
{
    /// <summary>
    /// Tempo médio, em minutos, entre a aprovação e a finalização das OS executadas.
    /// Pode filtrar por serviço e por período de finalização (datas ISO 8601).
    /// </summary>
    [HttpGet("tempo-medio-execucao")]
    [ProducesResponseType<TempoMedioDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> TempoMedioExecucao(
        CancellationToken ct, Guid? servicoId = null, DateTimeOffset? de = null, DateTimeOffset? ate = null) =>
        Ok(await consultas.TempoMedioAsync(servicoId, de, ate, ct));
}
