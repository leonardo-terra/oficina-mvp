using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Oficina.Application.Comum;
using Oficina.Domain.Comum;

namespace Oficina.Infrastructure.Persistencia;

internal sealed class UnitOfWork(OficinaDbContext db, IDespachanteEventos despachante) : IUnitOfWork
{
    public async Task SalvarAsync(CancellationToken ct)
    {
        var agregados = db.ChangeTracker.Entries<AgregadoRaiz>().Select(e => e.Entity).ToList();

        await db.SaveChangesAsync(ct);

        var eventos = agregados.SelectMany(a => a.Eventos).ToList();
        agregados.ForEach(a => a.LimparEventos());

        // O commit já aconteceu: cancelar a requisição não pode descartar os eventos.
        await despachante.DespacharAsync(eventos, CancellationToken.None);
    }
}

internal sealed class DespachanteEventos(IServiceProvider servicos, ILogger<DespachanteEventos> log) : IDespachanteEventos
{
    public async Task DespacharAsync(IReadOnlyList<IEventoDominio> eventos, CancellationToken ct)
    {
        foreach (var evento in eventos)
        {
            var contrato = typeof(IManipuladorEvento<>).MakeGenericType(evento.GetType());
            var metodo = contrato.GetMethod(nameof(IManipuladorEvento<IEventoDominio>.TratarAsync))!;

            foreach (var manipulador in servicos.GetServices(contrato))
            {
                try
                {
                    await (Task)metodo.Invoke(manipulador, [evento, ct])!;
                }
                catch (Exception erro)
                {
                    log.LogError(erro, "Falha ao tratar o evento {Evento}", evento.GetType().Name);
                }
            }
        }
    }
}
