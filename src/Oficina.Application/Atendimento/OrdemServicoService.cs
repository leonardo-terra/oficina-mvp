using Oficina.Application.Cadastro;
using Oficina.Application.Catalogo;
using Oficina.Application.Comum;
using Oficina.Application.Estoque;
using Oficina.Domain.Atendimento;
using Oficina.Domain.Cadastro;
using Oficina.Domain.Comum;

namespace Oficina.Application.Atendimento;

/// <summary>Casos de uso administrativos da ordem de serviço. Cada um grava uma única vez.</summary>
public sealed class OrdemServicoService(
    IOrdemServicoRepository ordens,
    IClienteRepository clientes,
    IVeiculoRepository veiculos,
    IServicoCatalogoRepository catalogo,
    IItemEstoqueRepository estoque,
    IUnitOfWork uow,
    TimeProvider relogio)
{
    private const int MaximoDeLinhas = 100;

    private DateTimeOffset Agora => relogio.GetUtcNow();

    public async Task<AberturaOsDto> AbrirAsync(AbrirOsRequest pedido, CancellationToken ct)
    {
        var documento = Documento.Criar(pedido.DocumentoCliente);
        var dadosVeiculo = pedido.Veiculo ?? throw new DadoInvalidoException("Veículo é obrigatório.");
        var placa = Placa.Criar(dadosVeiculo.Placa);
        var servicosPedidos = Linhas(pedido.Servicos);
        var pecasPedidas = Linhas(pedido.Pecas);

        var cliente = await clientes.ObterPorDocumentoAsync(documento, ct)
            ?? throw new NaoEncontradoException("Cliente não cadastrado. Cadastre-o em POST /api/clientes.");

        var veiculo = await veiculos.ObterPorPlacaAsync(placa, ct);
        var veiculoNovo = veiculo is null;
        if (veiculo is not null && veiculo.ClienteId != cliente.Id)
            throw new ConflitoException("Esta placa está cadastrada para outro cliente.");

        veiculo ??= Veiculo.Criar(
            cliente.Id, placa, dadosVeiculo.Marca!, dadosVeiculo.Modelo!,
            dadosVeiculo.Ano ?? throw new DadoInvalidoException("Ano é obrigatório para um veículo novo."),
            Agora.Year);

        var os = OrdemServico.Abrir(cliente.Id, veiculo.Id, Agora);
        foreach (var linha in servicosPedidos)
            await IncluirServicoAsync(os, linha, ct);
        foreach (var linha in pecasPedidas)
            await IncluirPecaAsync(os, linha, ct);

        // Veículo e OS entram na mesma gravação: ou os dois, ou nenhum.
        if (veiculoNovo)
            veiculos.Adicionar(veiculo);
        ordens.Adicionar(os);
        await uow.SalvarAsync(ct);

        return new AberturaOsDto(os.Id, os.Status, os.CodigoAcompanhamento);
    }

    public Task<OsItensDto> IniciarDiagnosticoAsync(Guid id, CancellationToken ct) =>
        AlterarAsync(id, os => os.IniciarDiagnostico(Agora), ct);

    public async Task<OsItensDto> AdicionarServicoAsync(Guid id, ItemSolicitadoDto linha, CancellationToken ct)
    {
        var os = await CarregarAsync(id, ct);
        await IncluirServicoAsync(os, linha, ct);
        await uow.SalvarAsync(ct);
        return OsItensDto.De(os);
    }

    public async Task<OsItensDto> AdicionarPecaAsync(Guid id, ItemSolicitadoDto linha, CancellationToken ct)
    {
        var os = await CarregarAsync(id, ct);
        await IncluirPecaAsync(os, linha, ct);
        await uow.SalvarAsync(ct);
        return OsItensDto.De(os);
    }

    public Task<OsItensDto> RemoverServicoAsync(Guid id, Guid servicoId, CancellationToken ct) =>
        AlterarAsync(
            id,
            os =>
            {
                ExigirNaOs(os.Servicos.Any(l => l.ServicoId == servicoId));
                os.RemoverServico(servicoId);
            },
            ct);

    public Task<OsItensDto> RemoverPecaAsync(Guid id, Guid itemId, CancellationToken ct) =>
        AlterarAsync(
            id,
            os =>
            {
                ExigirNaOs(os.Pecas.Any(l => l.ItemEstoqueId == itemId));
                os.RemoverPeca(itemId);
            },
            ct);

    /// <summary>Conclui o diagnóstico: calcula o orçamento e o deixa disponível ao cliente.</summary>
    public async Task<OrcamentoDto> GerarOrcamentoAsync(Guid id, CancellationToken ct)
    {
        var os = await CarregarAsync(id, ct);
        var orcamento = os.GerarOrcamento(Agora);
        await uow.SalvarAsync(ct);
        return OrcamentoDto.De(orcamento);
    }

    public Task<OsItensDto> EncerrarSemExecucaoAsync(Guid id, CancellationToken ct) =>
        AlterarAsync(id, os => os.EncerrarSemExecucao(Agora), ct);

    public Task<OsItensDto> FinalizarAsync(Guid id, CancellationToken ct) =>
        AlterarAsync(id, os => os.Finalizar(Agora), ct);

    public Task<OsItensDto> RegistrarEntregaAsync(Guid id, CancellationToken ct) =>
        AlterarAsync(id, os => os.RegistrarEntrega(Agora), ct);

    private static IReadOnlyList<ItemSolicitadoDto> Linhas(IReadOnlyList<ItemSolicitadoDto>? linhas)
    {
        if (linhas is null)
            return [];
        if (linhas.Count > MaximoDeLinhas)
            throw new DadoInvalidoException($"Informe no máximo {MaximoDeLinhas} itens por lista.");
        if (linhas.Any(l => l is null))
            throw new DadoInvalidoException("A lista de itens não aceita valores nulos.");
        return linhas;
    }

    private static void ExigirNaOs(bool presente)
    {
        if (!presente)
            throw new NaoEncontradoException("O item não está na ordem de serviço.");
    }

    private async Task IncluirServicoAsync(OrdemServico os, ItemSolicitadoDto linha, CancellationToken ct)
    {
        var servico = await catalogo.ObterAsync(linha.Id, ct)
            ?? throw new NaoEncontradoException($"Serviço {linha.Id} não encontrado.");
        os.AdicionarServico(servico, linha.Quantidade);
    }

    private async Task IncluirPecaAsync(OrdemServico os, ItemSolicitadoDto linha, CancellationToken ct)
    {
        var item = await estoque.ObterAsync(linha.Id, ct)
            ?? throw new NaoEncontradoException($"Peça ou insumo {linha.Id} não encontrado.");
        os.AdicionarPeca(item, linha.Quantidade);
    }

    private async Task<OsItensDto> AlterarAsync(Guid id, Action<OrdemServico> operacao, CancellationToken ct)
    {
        var os = await CarregarAsync(id, ct);
        operacao(os);
        await uow.SalvarAsync(ct);
        return OsItensDto.De(os);
    }

    private async Task<OrdemServico> CarregarAsync(Guid id, CancellationToken ct) =>
        await ordens.ObterAsync(id, ct) ?? throw new NaoEncontradoException("Ordem de serviço não encontrada.");
}
