using Oficina.Domain.Comum;

namespace Oficina.Application.Comum;

public interface IUnitOfWork
{
    /// <summary>Grava tudo em uma transação e, depois do commit, despacha os eventos de domínio.</summary>
    Task SalvarAsync(CancellationToken ct);
}

public interface IDespachanteEventos
{
    Task DespacharAsync(IReadOnlyList<IEventoDominio> eventos, CancellationToken ct);
}

public interface IManipuladorEvento<in T>
    where T : IEventoDominio
{
    Task TratarAsync(T evento, CancellationToken ct);
}

public sealed class NaoEncontradoException(string mensagem) : Exception(mensagem);

public sealed class ConflitoException(string mensagem) : Exception(mensagem);
