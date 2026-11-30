using Microsoft.EntityFrameworkCore;
using Oficina.Application.Atendimento;
using Oficina.Domain.Atendimento;

namespace Oficina.Infrastructure.Persistencia.Repositorios;

internal sealed class OrdemServicoRepository(OficinaDbContext db)
    : Repositorio<OrdemServico>(db), IOrdemServicoRepository
{
    private IQueryable<OrdemServico> Completa => Conjunto
        .Include(o => o.Servicos)
        .Include(o => o.Pecas)
        .Include(o => o.Orcamentos).ThenInclude(o => o.Linhas)
        .Include(o => o.Historico)
        .AsSplitQuery();

    public override Task<OrdemServico?> ObterAsync(Guid id, CancellationToken ct) =>
        Completa.SingleOrDefaultAsync(o => o.Id == id, ct);

    public Task<OrdemServico?> ObterPorCodigoAsync(string codigo, CancellationToken ct) =>
        Completa.SingleOrDefaultAsync(o => o.CodigoAcompanhamento == codigo, ct);
}
