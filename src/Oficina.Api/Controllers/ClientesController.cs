using Microsoft.AspNetCore.Mvc;
using Oficina.Application.Cadastro;
using Oficina.Application.Comum;

namespace Oficina.Api.Controllers;

[Route("api/clientes")]
[Tags("Clientes")]
public sealed class ClientesController(ClienteService servico) : ControllerAdministrativo
{
    /// <summary>Cadastra um cliente identificado por CPF ou CNPJ.</summary>
    [HttpPost]
    [ProducesResponseType<ClienteDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Criar(ClienteRequest pedido, CancellationToken ct)
    {
        var cliente = await servico.CriarAsync(pedido, ct);
        return CreatedAtAction(nameof(Obter), new { id = cliente.Id }, cliente);
    }

    /// <summary>Lista os clientes em ordem alfabética.</summary>
    [HttpGet]
    public Task<Pagina<ClienteDto>> Listar(
        CancellationToken ct, int pagina = 1, int tamanho = Paginacao.TamanhoPadrao) =>
        servico.ListarAsync(pagina, tamanho, ct);

    /// <summary>Detalha um cliente.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType<ClienteDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obter(Guid id, CancellationToken ct) => Ok(await servico.ObterAsync(id, ct));

    /// <summary>Busca um cliente pelo CPF/CNPJ, enviado no corpo para não aparecer em URLs.</summary>
    [HttpPost("consulta")]
    [ProducesResponseType<ClienteDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Consultar(ConsultaClienteRequest pedido, CancellationToken ct) =>
        Ok(await servico.ConsultarPorDocumentoAsync(pedido.Documento, ct));

    /// <summary>Atualiza nome, e-mail e telefone. O documento não muda.</summary>
    [HttpPut("{id:guid}")]
    [ProducesResponseType<ClienteDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Atualizar(Guid id, AtualizarClienteRequest pedido, CancellationToken ct) =>
        Ok(await servico.AtualizarAsync(id, pedido, ct));

    /// <summary>Exclui um cliente sem veículos nem ordens de serviço.</summary>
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
