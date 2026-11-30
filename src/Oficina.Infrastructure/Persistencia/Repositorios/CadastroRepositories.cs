using Microsoft.EntityFrameworkCore;
using Oficina.Application.Cadastro;
using Oficina.Application.Comum;
using Oficina.Domain.Cadastro;

namespace Oficina.Infrastructure.Persistencia.Repositorios;

internal sealed class ClienteRepository(OficinaDbContext db) : Repositorio<Cliente>(db), IClienteRepository
{
    public Task<Cliente?> ObterPorDocumentoAsync(Documento documento, CancellationToken ct) =>
        Conjunto.SingleOrDefaultAsync(c => c.Documento == documento, ct);

    public Task<Pagina<Cliente>> ListarAsync(int pagina, int tamanho, CancellationToken ct) =>
        PaginarAsync(Conjunto.OrderBy(c => c.Nome).ThenBy(c => c.Id), pagina, tamanho, ct);
}

internal sealed class VeiculoRepository(OficinaDbContext db) : Repositorio<Veiculo>(db), IVeiculoRepository
{
    public Task<Veiculo?> ObterPorPlacaAsync(Placa placa, CancellationToken ct) =>
        Conjunto.SingleOrDefaultAsync(v => v.Placa == placa, ct);

    public Task<Pagina<Veiculo>> ListarAsync(Guid? clienteId, int pagina, int tamanho, CancellationToken ct) =>
        PaginarAsync(
            Conjunto.Where(v => clienteId == null || v.ClienteId == clienteId).OrderBy(v => v.Id),
            pagina, tamanho, ct);
}
