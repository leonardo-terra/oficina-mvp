using Microsoft.AspNetCore.Mvc;
using Oficina.Application.Catalogo;
using Oficina.Application.Comum;

namespace Oficina.Api.Controllers;

[Route("api/servicos")]
[Tags("Serviços")]
public sealed class ServicosController(ServicoCatalogoService servico) : ControllerAdministrativo
{
    /// <summary>Cadastra um serviço do catálogo.</summary>
    [HttpPost]
    [ProducesResponseType<ServicoDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Criar(ServicoRequest pedido, CancellationToken ct)
    {
        var criado = await servico.CriarAsync(pedido, ct);
        return CreatedAtAction(nameof(Obter), new { id = criado.Id }, criado);
    }

    /// <summary>Lista os serviços em ordem alfabética.</summary>
    [HttpGet]
    public Task<Pagina<ServicoDto>> Listar(
        CancellationToken ct, int pagina = 1, int tamanho = Paginacao.TamanhoPadrao) =>
        servico.ListarAsync(pagina, tamanho, ct);

    /// <summary>Detalha um serviço.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<ServicoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obter(Guid id, CancellationToken ct) => Ok(await servico.ObterAsync(id, ct));

    /// <summary>Atualiza um serviço. Orçamentos já gerados mantêm o preço anterior.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType<ServicoDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Atualizar(Guid id, ServicoRequest pedido, CancellationToken ct) =>
        Ok(await servico.AtualizarAsync(id, pedido, ct));

    /// <summary>Exclui um serviço que não esteja em nenhuma ordem de serviço.</summary>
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
