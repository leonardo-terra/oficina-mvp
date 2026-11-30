using Microsoft.EntityFrameworkCore;
using Oficina.Application.Atendimento;
using Oficina.Application.Cadastro;
using Oficina.Application.Comum;
using Oficina.Domain.Atendimento;
using Oficina.Domain.Cadastro;

namespace Oficina.Infrastructure.Persistencia.Repositorios;

internal sealed class ConsultaOrdemServico(OficinaDbContext db) : IConsultaOrdemServico
{
    public async Task<Pagina<OrdemServicoResumoDto>> ListarAsync(
        StatusOrdemServico? status, int pagina, int tamanho, CancellationToken ct)
    {
        var ordens = db.OrdensServico.AsNoTracking().Where(o => status == null || o.Status == status);
        var total = await ordens.CountAsync(ct);

        var linhas = await (
                from os in ordens
                join cliente in db.Set<Cliente>() on os.ClienteId equals cliente.Id
                join veiculo in db.Set<Veiculo>() on os.VeiculoId equals veiculo.Id
                orderby os.CriadaEm, os.Id
                select new
                {
                    os.Id,
                    os.Status,
                    cliente.Nome,
                    veiculo.Placa,
                    os.CriadaEm,
                    Orcamento = os.Orcamentos.OrderByDescending(o => o.Numero).Select(o => o.Total).FirstOrDefault(),
                })
            .Skip((pagina - 1) * tamanho)
            .Take(tamanho)
            .ToListAsync(ct);

        return new Pagina<OrdemServicoResumoDto>(
            [.. linhas.Select(l => new OrdemServicoResumoDto(
                l.Id, l.Status, l.Nome, l.Placa.Valor, l.CriadaEm, l.Orcamento?.Valor))],
            pagina, tamanho, total);
    }

    public async Task<OrdemServicoDetalheDto?> DetalharAsync(Guid id, CancellationToken ct)
    {
        var os = await db.OrdensServico.AsNoTracking()
            .Include(o => o.Servicos)
            .Include(o => o.Pecas)
            .Include(o => o.Orcamentos).ThenInclude(o => o.Linhas)
            .Include(o => o.Historico)
            .AsSplitQuery()
            .SingleOrDefaultAsync(o => o.Id == id, ct);
        if (os is null)
            return null;

        var cliente = await db.Set<Cliente>().AsNoTracking().SingleAsync(c => c.Id == os.ClienteId, ct);
        var veiculo = await db.Set<Veiculo>().AsNoTracking().SingleAsync(v => v.Id == os.VeiculoId, ct);
        var itens = OsItensDto.De(os);

        return new OrdemServicoDetalheDto(
            os.Id,
            os.Status,
            os.CodigoAcompanhamento,
            new ClienteResumoDto(cliente.Id, cliente.Nome, cliente.Documento.Mascarado),
            VeiculoDto.De(veiculo),
            itens.Servicos,
            itens.Pecas,
            [.. os.Orcamentos.OrderBy(o => o.Numero).Select(OrcamentoDto.De)],
            [.. os.Historico.Select(h => new HistoricoDto(h.Status, h.OcorridoEm))],
            os.CriadaEm,
            os.InicioExecucaoEm,
            os.FinalizadaEm,
            os.EntregueEm);
    }

    public async Task<IReadOnlyList<ExecucaoDto>> ListarExecucoesAsync(
        Guid? servicoId, DateTimeOffset? de, DateTimeOffset? ate, CancellationToken ct) =>
        await db.OrdensServico.AsNoTracking()
            .Where(o => o.InicioExecucaoEm != null && o.FinalizadaEm != null)
            .Where(o => servicoId == null || o.Servicos.Any(s => s.ServicoId == servicoId))
            .Where(o => de == null || o.FinalizadaEm >= de)
            .Where(o => ate == null || o.FinalizadaEm <= ate)
            .Select(o => new ExecucaoDto(o.InicioExecucaoEm!.Value, o.FinalizadaEm!.Value))
            .ToListAsync(ct);
}
