using Oficina.Application.Atendimento;
using Oficina.Domain.Atendimento;
using Oficina.Domain.Cadastro;
using Oficina.Domain.Catalogo;
using Oficina.Domain.Estoque;
using Oficina.UnitTests.Atendimento;

namespace Oficina.UnitTests.Falsos;

internal sealed class OrdensEmMemoria : RepositorioEmMemoria<OrdemServico>, IOrdemServicoRepository
{
    public Task<OrdemServico?> ObterPorCodigoAsync(string codigo, CancellationToken ct) =>
        Task.FromResult(Itens.Find(o => o.CodigoAcompanhamento == codigo));
}

/// <summary>Repositórios em memória e atalhos para montar os cenários de atendimento.</summary>
internal sealed class Ambiente
{
    public ClientesEmMemoria Clientes { get; } = new();

    public VeiculosEmMemoria Veiculos { get; } = new();

    public ServicosEmMemoria Servicos { get; } = new();

    public ItensEmMemoria Itens { get; } = new();

    public OrdensEmMemoria Ordens { get; } = new();

    public UnitOfWorkFalso Uow { get; } = new();

    public OrdemServicoService Servico =>
        new(Ordens, Clientes, Veiculos, Servicos, Itens, Uow, TimeProvider.System);

    public AcompanhamentoService Acompanhamento =>
        new(Ordens, Clientes, Veiculos, Itens, Uow, TimeProvider.System);

    public Cliente NovoCliente(string documento)
    {
        var cliente = Cliente.Criar("Ana", Documento.Criar(documento), Email.Criar("ana@exemplo.com"), "11999990000");
        Clientes.Adicionar(cliente);
        return cliente;
    }

    public Veiculo NovoVeiculo(Guid clienteId, string placa)
    {
        var veiculo = Veiculo.Criar(clienteId, Placa.Criar(placa), "Fiat", "Uno", 2020, 2026);
        Veiculos.Adicionar(veiculo);
        return veiculo;
    }

    public ServicoCatalogo NovoServico(decimal preco)
    {
        var servico = Cenarios.Servico(preco);
        Servicos.Adicionar(servico);
        return servico;
    }

    public ItemEstoque NovaPeca(decimal preco, int saldo)
    {
        var peca = Cenarios.Peca(preco, saldo);
        Itens.Adicionar(peca);
        return peca;
    }
}
