using Oficina.Application.Cadastro;
using Oficina.Application.Comum;
using Oficina.Domain.Cadastro;
using Oficina.Domain.Comum;

namespace Oficina.UnitTests.Falsos;

internal sealed class UnitOfWorkFalso : IUnitOfWork
{
    public int Gravacoes { get; private set; }

    public Task SalvarAsync(CancellationToken ct)
    {
        Gravacoes++;
        return Task.CompletedTask;
    }
}

internal abstract class RepositorioEmMemoria<T>
    where T : Entidade
{
    public List<T> Itens { get; } = [];

    public Task<T?> ObterAsync(Guid id, CancellationToken ct) => Task.FromResult(Itens.Find(i => i.Id == id));

    public Task<Pagina<T>> ListarAsync(int pagina, int tamanho, CancellationToken ct) =>
        Task.FromResult(new Pagina<T>([.. Itens.Skip((pagina - 1) * tamanho).Take(tamanho)], pagina, tamanho, Itens.Count));

    public void Adicionar(T item) => Itens.Add(item);

    public void Remover(T item) => Itens.Remove(item);
}

internal sealed class ClientesEmMemoria : RepositorioEmMemoria<Cliente>, IClienteRepository
{
    public Task<Cliente?> ObterPorDocumentoAsync(Documento documento, CancellationToken ct) =>
        Task.FromResult(Itens.Find(c => c.Documento == documento));
}

internal sealed class VeiculosEmMemoria : RepositorioEmMemoria<Veiculo>, IVeiculoRepository
{
    public Task<Veiculo?> ObterPorPlacaAsync(Placa placa, CancellationToken ct) =>
        Task.FromResult(Itens.Find(v => v.Placa == placa));

    public Task<Pagina<Veiculo>> ListarAsync(Guid? clienteId, int pagina, int tamanho, CancellationToken ct)
    {
        var filtrados = Itens.Where(v => clienteId is null || v.ClienteId == clienteId).ToList();
        return Task.FromResult(new Pagina<Veiculo>(
            [.. filtrados.Skip((pagina - 1) * tamanho).Take(tamanho)], pagina, tamanho, filtrados.Count));
    }
}
