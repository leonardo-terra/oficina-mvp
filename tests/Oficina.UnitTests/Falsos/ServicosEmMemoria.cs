using Oficina.Application.Catalogo;
using Oficina.Domain.Catalogo;

namespace Oficina.UnitTests.Falsos;

internal sealed class ServicosEmMemoria : RepositorioEmMemoria<ServicoCatalogo>, IServicoCatalogoRepository
{
    public Task<bool> ExisteNomeAsync(string nome, Guid? exceto, CancellationToken ct) =>
        Task.FromResult(Itens.Any(s => s.Id != exceto && s.Nome.Equals(nome, StringComparison.OrdinalIgnoreCase)));
}
