using Microsoft.AspNetCore.Mvc;
using Oficina.Application.Atendimento;

namespace Oficina.Api.Controllers;

[Route("api/ordens-servico")]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
[ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
public sealed class OrdensServicoController(OrdemServicoService servico) : ControllerAdministrativo
{
    /// <summary>Abre uma OS para um cliente identificado por CPF/CNPJ, cadastrando o veículo se preciso.</summary>
    [HttpPost]
    [ProducesResponseType<AberturaOsDto>(StatusCodes.Status201Created)]
    public async Task<IActionResult> Abrir(AbrirOsRequest pedido, CancellationToken ct)
    {
        var aberta = await servico.AbrirAsync(pedido, ct);
        return Created($"/api/ordens-servico/{aberta.Id}", aberta);
    }

    /// <summary>Inicia o diagnóstico (Recebida → Em diagnóstico).</summary>
    [HttpPost("{id:guid}/diagnostico")]
    [ProducesResponseType<OsItensDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> IniciarDiagnostico(Guid id, CancellationToken ct) =>
        Ok(await servico.IniciarDiagnosticoAsync(id, ct));

    /// <summary>Inclui um serviço. Repetir o serviço soma a quantidade.</summary>
    [HttpPost("{id:guid}/servicos")]
    [ProducesResponseType<OsItensDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> AdicionarServico(Guid id, ItemSolicitadoDto linha, CancellationToken ct) =>
        Ok(await servico.AdicionarServicoAsync(id, linha, ct));

    /// <summary>Inclui uma peça ou insumo. Repetir o item soma a quantidade.</summary>
    [HttpPost("{id:guid}/pecas")]
    [ProducesResponseType<OsItensDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> AdicionarPeca(Guid id, ItemSolicitadoDto linha, CancellationToken ct) =>
        Ok(await servico.AdicionarPecaAsync(id, linha, ct));

    /// <summary>Remove um serviço da OS.</summary>
    [HttpDelete("{id:guid}/servicos/{servicoId:guid}")]
    [ProducesResponseType<OsItensDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> RemoverServico(Guid id, Guid servicoId, CancellationToken ct) =>
        Ok(await servico.RemoverServicoAsync(id, servicoId, ct));

    /// <summary>Remove uma peça ou insumo da OS.</summary>
    [HttpDelete("{id:guid}/pecas/{itemId:guid}")]
    [ProducesResponseType<OsItensDto>(StatusCodes.Status200OK)]
    public async Task<IActionResult> RemoverPeca(Guid id, Guid itemId, CancellationToken ct) =>
        Ok(await servico.RemoverPecaAsync(id, itemId, ct));
}
