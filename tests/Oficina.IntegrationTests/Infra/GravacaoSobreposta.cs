using Microsoft.AspNetCore.TestHost;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Oficina.Application.Comum;

namespace Oficina.IntegrationTests.Infra;

/// <summary>
/// Força a sobreposição de duas requisições: quando armado, ambas precisam chegar à gravação
/// (já com os dados carregados) antes que qualquer uma grave; depois gravam uma de cada vez.
/// </summary>
internal sealed class GravacaoSobreposta
{
    private readonly TaskCompletionSource _asDuasChegaram = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly SemaphoreSlim _vez = new(1, 1);
    private int _chegadas;
    private bool _armado;

    public void Armar() => _armado = true;

    public WebApplicationFactory<Program> Aplicar(WebApplicationFactory<Program> api) =>
        api.WithWebHostBuilder(b => b.ConfigureTestServices(servicos =>
        {
            var real = servicos.Single(s => s.ServiceType == typeof(IUnitOfWork)).ImplementationType!;
            servicos.RemoveAll<IUnitOfWork>();
            servicos.AddScoped<IUnitOfWork>(sp =>
                new Decorador(this, (IUnitOfWork)ActivatorUtilities.CreateInstance(sp, real)));
        }));

    private sealed class Decorador(GravacaoSobreposta controle, IUnitOfWork real) : IUnitOfWork
    {
        public async Task SalvarAsync(CancellationToken ct)
        {
            if (!controle._armado)
            {
                await real.SalvarAsync(ct);
                return;
            }

            if (Interlocked.Increment(ref controle._chegadas) == 2)
                controle._asDuasChegaram.SetResult();
            await controle._asDuasChegaram.Task.WaitAsync(TimeSpan.FromSeconds(30), ct);

            await controle._vez.WaitAsync(ct);
            try
            {
                await real.SalvarAsync(ct);
            }
            finally
            {
                controle._vez.Release();
            }
        }
    }
}
