using Oficina.Application.Catalogo;
using Oficina.Domain.Catalogo;

namespace Oficina.UnitTests.Falsos;

internal sealed class ServicosEmMemoria : RepositorioEmMemoria<ServicoCatalogo>, IServicoCatalogoRepository
{
    public List<string> NomesConsultados { get; } = [];

    public Task<bool> ExisteNomeAsync(string nome, Guid? exceto, CancellationToken ct)
    {
        NomesConsultados.Add(nome);
        return Task.FromResult(
            Itens.Any(s => s.Id != exceto && s.Nome.Equals(nome, StringComparison.OrdinalIgnoreCase)));
    }
}
