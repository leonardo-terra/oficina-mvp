using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Oficina.Application.Atendimento;

namespace Oficina.Api.Controllers;

/// <summary>APIs do cliente. Não usam JWT: a credencial é o código de acompanhamento.</summary>
[ApiController]
[Route("api/acompanhamento/{codigo}")]
[Tags("Acompanhamento (cliente)")]
[AllowAnonymous]
[EnableRateLimiting(Politicas.LimitePublico)]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[Produces("application/json")]
[ProducesResponseType<AcompanhamentoDto>(StatusCodes.Status200OK)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
[ProducesResponseType(StatusCodes.Status429TooManyRequests)]
public sealed class AcompanhamentoController(AcompanhamentoService servico) : ControllerBase
{
    /// <summary>Consulta o andamento da ordem de serviço.</summary>
    [HttpGet]
    public async Task<IActionResult> Consultar(string codigo, CancellationToken ct) =>
        Ok(await servico.ConsultarAsync(codigo, ct));

    /// <summary>Aprova o orçamento. Exige o CPF/CNPJ do cliente da OS.</summary>
    [HttpPost("orcamento/aprovacao")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Aprovar(string codigo, AprovacaoRequest pedido, CancellationToken ct) =>
        Ok(await servico.AprovarAsync(codigo, pedido, ct));

    /// <summary>Rejeita o orçamento, com motivo opcional. Exige o CPF/CNPJ do cliente da OS.</summary>
    [HttpPost("orcamento/rejeicao")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Rejeitar(string codigo, RejeicaoRequest pedido, CancellationToken ct) =>
        Ok(await servico.RejeitarAsync(codigo, pedido, ct));
}
