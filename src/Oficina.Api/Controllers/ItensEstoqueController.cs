using Microsoft.AspNetCore.Mvc;
using Oficina.Application.Comum;
using Oficina.Application.Estoque;

namespace Oficina.Api.Controllers;

[Route("api/itens-estoque")]
[Tags("Estoque")]
public sealed class ItensEstoqueController(EstoqueService servico) : ControllerAdministrativo
{
    /// <summary>Cadastra uma peça ou um insumo.</summary>
    [HttpPost]
    [ProducesResponseType<ItemEstoqueDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Criar(ItemEstoqueRequest pedido, CancellationToken ct)
    {
        var item = await servico.CriarAsync(pedido, ct);
        return CreatedAtAction(nameof(Obter), new { id = item.Id }, item);
    }

    /// <summary>Lista peças e insumos com o saldo atual.</summary>
    [HttpGet]
    public Task<Pagina<ItemEstoqueDto>> Listar(
        CancellationToken ct, int pagina = 1, int tamanho = Paginacao.TamanhoPadrao) =>
        servico.ListarAsync(pagina, tamanho, ct);

    /// <summary>Detalha um item.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<ItemEstoqueDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obter(Guid id, CancellationToken ct) => Ok(await servico.ObterAsync(id, ct));

    /// <summary>Atualiza nome, tipo e preço. O saldo só muda por movimentações.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType<ItemEstoqueDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Atualizar(Guid id, AtualizarItemRequest pedido, CancellationToken ct) =>
        Ok(await servico.AtualizarAsync(id, pedido, ct));

    /// <summary>Exclui um item sem saídas e sem uso em ordens de serviço.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Excluir(Guid id, CancellationToken ct)
    {
        await servico.ExcluirAsync(id, ct);
        return NoContent();
    }

    /// <summary>Registra a entrada de unidades no estoque.</summary>
    [HttpPost("{id:guid}/entradas")]
    [ProducesResponseType<ItemEstoqueDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RegistrarEntrada(Guid id, EntradaRequest pedido, CancellationToken ct) =>
        Ok(await servico.RegistrarEntradaAsync(id, pedido, ct));

    /// <summary>Ajusta o saldo após contagem, com motivo obrigatório.</summary>
    [HttpPost("{id:guid}/ajustes")]
    [ProducesResponseType<ItemEstoqueDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Ajustar(Guid id, AjusteRequest pedido, CancellationToken ct) =>
        Ok(await servico.AjustarAsync(id, pedido, ct));

    /// <summary>Histórico de movimentações, da mais antiga para a mais nova.</summary>
    [HttpGet("{id:guid}/movimentacoes")]
    [ProducesResponseType<Pagina<MovimentacaoDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ListarMovimentacoes(
        Guid id, CancellationToken ct, int pagina = 1, int tamanho = Paginacao.TamanhoPadrao) =>
        Ok(await servico.ListarMovimentacoesAsync(id, pagina, tamanho, ct));
}
