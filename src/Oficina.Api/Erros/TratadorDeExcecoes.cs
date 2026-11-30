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
            _ when ErroDeBanco(erro, "23505", "23503", "23001", "23514", "40001", "40P01") =>
                (StatusCodes.Status409Conflict, "A operação conflita com dados existentes."),
            // Rede de segurança: texto que o PostgreSQL não consegue armazenar.
            _ when ErroDeBanco(erro, "22021", "22P05") =>
                (StatusCodes.Status400BadRequest, "O texto contém caracteres inválidos."),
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

    // Os códigos de conflito são: unicidade, chave estrangeira, restrição, check, serialização e deadlock.
    private static bool ErroDeBanco(Exception erro, params string[] codigos)
    {
        for (Exception? atual = erro; atual is not null; atual = atual.InnerException)
        {
            if (atual is PostgresException postgres && codigos.Contains(postgres.SqlState))
                return true;
        }

        return false;
    }
}
