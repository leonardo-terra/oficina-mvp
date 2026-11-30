using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Oficina.Application.Comum;
using Oficina.Domain.Comum;

namespace Oficina.Api.Erros;

internal sealed class TratadorDeExcecoes(IProblemDetailsService problemas, ILogger<TratadorDeExcecoes> log)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext contexto, Exception erro, CancellationToken ct)
    {
        var (status, detalhe) = erro switch
        {
            DadoInvalidoException => (StatusCodes.Status400BadRequest, erro.Message),
            BadHttpRequestException => (StatusCodes.Status400BadRequest, "Requisição inválida."),
            NaoEncontradoException => (StatusCodes.Status404NotFound, erro.Message),
            ConflitoException or RegraDeNegocioException => (StatusCodes.Status409Conflict, erro.Message),
            DbUpdateConcurrencyException => (StatusCodes.Status409Conflict,
                "O registro foi alterado por outra operação. Tente novamente."),
            _ when ConflitoDeBanco(erro) => (StatusCodes.Status409Conflict,
                "A operação conflita com dados existentes."),
            _ => (StatusCodes.Status500InternalServerError, "Erro interno."),
        };

        if (status == StatusCodes.Status500InternalServerError)
            log.LogError(erro, "Erro não tratado");

        contexto.Response.StatusCode = status;
        return await problemas.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = contexto,
            ProblemDetails = new ProblemDetails { Status = status, Detail = detalhe },
        });
    }

    // Unicidade, chave estrangeira, restrição, check, serialização e deadlock.
    private static bool ConflitoDeBanco(Exception erro)
    {
        for (Exception? atual = erro; atual is not null; atual = atual.InnerException)
        {
            if (atual is PostgresException { SqlState: "23505" or "23503" or "23001" or "23514" or "40001" or "40P01" })
                return true;
        }

        return false;
    }
}
