using Microsoft.AspNetCore.Mvc;
using Oficina.Application.Cadastro;
using Oficina.Application.Comum;

namespace Oficina.Api.Controllers;

[Route("api/veiculos")]
[Tags("Veículos")]
public sealed class VeiculosController(VeiculoService servico) : ControllerAdministrativo
{
    /// <summary>Cadastra um veículo de um cliente.</summary>
    [HttpPost]
    [ProducesResponseType<VeiculoDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Criar(VeiculoRequest pedido, CancellationToken ct)
    {
        var veiculo = await servico.CriarAsync(pedido, ct);
        return CreatedAtAction(nameof(Obter), new { id = veiculo.Id }, veiculo);
    }

    /// <summary>Lista veículos, opcionalmente de um cliente.</summary>
    [HttpGet]
    public Task<Pagina<VeiculoDto>> Listar(
        CancellationToken ct, Guid? clienteId = null, int pagina = 1, int tamanho = Paginacao.TamanhoPadrao) =>
        servico.ListarAsync(clienteId, pagina, tamanho, ct);

    /// <summary>Detalha um veículo.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<VeiculoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obter(Guid id, CancellationToken ct) => Ok(await servico.ObterAsync(id, ct));

    /// <summary>Atualiza marca, modelo e ano. A placa não muda.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType<VeiculoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Atualizar(Guid id, AtualizarVeiculoRequest pedido, CancellationToken ct) =>
        Ok(await servico.AtualizarAsync(id, pedido, ct));

    /// <summary>Exclui um veículo sem ordens de serviço.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Excluir(Guid id, CancellationToken ct)
    {
        await servico.ExcluirAsync(id, ct);
        return NoContent();
    }
}
