using System.Security.Cryptography;
using Oficina.Domain.Catalogo;
using Oficina.Domain.Comum;
using Oficina.Domain.Estoque;

namespace Oficina.Domain.Atendimento;

/// <summary>Raiz do agregado central: do recebimento do veículo à entrega.</summary>
public sealed class OrdemServico : AgregadoRaiz
{
    public const int QuantidadeMaxima = ItemEstoque.QuantidadeMaxima;
    private const int TamanhoMaximoMotivo = 500;

    private readonly List<LinhaServico> _servicos = [];
    private readonly List<LinhaPeca> _pecas = [];
    private readonly List<Orcamento> _orcamentos = [];
    private readonly List<HistoricoStatus> _historico = [];

    private OrdemServico()
    {
    }

    public Guid ClienteId { get; private set; }

    public Guid VeiculoId { get; private set; }

    public StatusOrdemServico Status { get; private set; }

    /// <summary>Segredo de 128 bits que dá ao cliente acesso à própria OS.</summary>
    public string CodigoAcompanhamento { get; private set; } = "";

    /// <summary>
    /// Muda em toda alteração, inclusive nas que só tocam filhos, para que a concorrência
    /// otimista da raiz proteja o agregado inteiro.
    /// </summary>
    public int Revisao { get; private set; }

    public DateTimeOffset CriadaEm { get; private set; }

    public DateTimeOffset? InicioExecucaoEm { get; private set; }

    public DateTimeOffset? FinalizadaEm { get; private set; }

    public DateTimeOffset? EntregueEm { get; private set; }

    public IReadOnlyCollection<LinhaServico> Servicos => _servicos;

    public IReadOnlyCollection<LinhaPeca> Pecas => _pecas;

    public IReadOnlyCollection<Orcamento> Orcamentos => _orcamentos;

    public Orcamento? OrcamentoAtual => _orcamentos.MaxBy(o => o.Numero);

    public IReadOnlyList<HistoricoStatus> Historico => [.. _historico.OrderBy(h => h.Sequencia)];

    public static OrdemServico Abrir(Guid clienteId, Guid veiculoId, DateTimeOffset agora)
    {
        var os = new OrdemServico
        {
            ClienteId = clienteId,
            VeiculoId = veiculoId,
            CriadaEm = agora,
            CodigoAcompanhamento = Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLowerInvariant(),
        };
        os.MudarStatus(StatusOrdemServico.Recebida, agora);
        os.RegistrarEvento(new OrdemServicoAberta(os.Id, agora));
        return os;
    }

    public void AdicionarServico(ServicoCatalogo servico, int quantidade)
    {
        var existente = _servicos.Find(l => l.ServicoId == servico.Id);
        ValidarInclusao(quantidade, existente?.Quantidade ?? 0);

        if (existente is null)
            _servicos.Add(new LinhaServico(Id, servico.Id, servico.Nome, quantidade, servico.Preco));
        else
            existente.Somar(quantidade);
        Revisao++;
    }

    public void AdicionarPeca(ItemEstoque item, int quantidade)
    {
        var existente = _pecas.Find(l => l.ItemEstoqueId == item.Id);
        ValidarInclusao(quantidade, existente?.Quantidade ?? 0);

        if (existente is null)
            _pecas.Add(new LinhaPeca(Id, item.Id, item.Nome, quantidade, item.Preco));
        else
            existente.Somar(quantidade);
        Revisao++;
    }

    public void RemoverServico(Guid servicoId) => Remover(_servicos, l => l.ServicoId == servicoId);

    public void RemoverPeca(Guid itemEstoqueId) => Remover(_pecas, l => l.ItemEstoqueId == itemEstoqueId);

    public void IniciarDiagnostico(DateTimeOffset agora)
    {
        Exigir(StatusOrdemServico.Recebida, "iniciar o diagnóstico");
        MudarStatus(StatusOrdemServico.EmDiagnostico, agora);
        RegistrarEvento(new DiagnosticoIniciado(Id, agora));
    }

    public Orcamento GerarOrcamento(DateTimeOffset agora)
    {
        Exigir(StatusOrdemServico.EmDiagnostico, "gerar o orçamento");
        if (_servicos.Count == 0 && _pecas.Count == 0)
            throw new RegraDeNegocioException("Inclua ao menos um serviço ou peça antes de gerar o orçamento.");

        var linhas = _servicos
            .Select(l => (TipoLinha.Servico, l.ServicoId, l.Descricao, l.Quantidade, l.PrecoUnitario))
            .Concat(_pecas.Select(l => (TipoLinha.Peca, l.ItemEstoqueId, l.Descricao, l.Quantidade, l.PrecoUnitario)));
        var orcamento = Orcamento.Gerar(Id, _orcamentos.Count + 1, linhas, agora);

        _orcamentos.Add(orcamento);
        MudarStatus(StatusOrdemServico.AguardandoAprovacao, agora);
        RegistrarEvento(new OrcamentoGerado(Id, orcamento.Numero, orcamento.Total.Valor, agora));
        return orcamento;
    }

    public void AprovarOrcamento(DateTimeOffset agora)
    {
        Exigir(StatusOrdemServico.AguardandoAprovacao, "aprovar o orçamento");
        OrcamentoAtual!.Aprovar(agora);
        InicioExecucaoEm = agora;
        MudarStatus(StatusOrdemServico.EmExecucao, agora);
        RegistrarEvento(new OrcamentoAprovado(Id, OrcamentoAtual.Numero, agora));
    }

    public void RejeitarOrcamento(string? motivo, DateTimeOffset agora)
    {
        Exigir(StatusOrdemServico.AguardandoAprovacao, "rejeitar o orçamento");
        var motivoValido = Texto.Opcional(motivo, "Motivo", TamanhoMaximoMotivo);

        OrcamentoAtual!.Rejeitar(motivoValido.Length == 0 ? null : motivoValido, agora);
        MudarStatus(StatusOrdemServico.EmDiagnostico, agora);
        RegistrarEvento(new OrcamentoRejeitado(Id, OrcamentoAtual.Numero, agora));
    }

    public void EncerrarSemExecucao(DateTimeOffset agora)
    {
        Exigir(StatusOrdemServico.EmDiagnostico, "encerrar sem execução");
        if (OrcamentoAtual?.Situacao != SituacaoOrcamento.Rejeitado)
            throw new RegraDeNegocioException("Só é possível encerrar sem execução depois de um orçamento rejeitado.");

        FinalizadaEm = agora;
        MudarStatus(StatusOrdemServico.Finalizada, agora);
        RegistrarEvento(new OrdemServicoEncerradaSemExecucao(Id, agora));
    }

    public void Finalizar(DateTimeOffset agora)
    {
        Exigir(StatusOrdemServico.EmExecucao, "finalizar");
        FinalizadaEm = agora;
        MudarStatus(StatusOrdemServico.Finalizada, agora);
        RegistrarEvento(new OrdemServicoFinalizada(Id, agora));
    }

    public void RegistrarEntrega(DateTimeOffset agora)
    {
        Exigir(StatusOrdemServico.Finalizada, "registrar a entrega");
        EntregueEm = agora;
        MudarStatus(StatusOrdemServico.Entregue, agora);
        RegistrarEvento(new VeiculoEntregue(Id, agora));
    }

    private void MudarStatus(StatusOrdemServico novo, DateTimeOffset agora)
    {
        Status = novo;
        _historico.Add(new HistoricoStatus(Id, _historico.Count + 1, novo, agora));
        Revisao++;
    }

    private void Exigir(StatusOrdemServico esperado, string acao)
    {
        if (Status != esperado)
            throw new RegraDeNegocioException($"Não é possível {acao} com a OS no status {Status.Descricao()}.");
    }

    private void ExigirItensEditaveis()
    {
        if (Status is not (StatusOrdemServico.Recebida or StatusOrdemServico.EmDiagnostico))
            throw new RegraDeNegocioException($"Os itens não podem mudar com a OS no status {Status.Descricao()}.");
    }

    private void ValidarInclusao(int quantidade, int jaIncluida)
    {
        ExigirItensEditaveis();
        if (quantidade < 1 || quantidade > QuantidadeMaxima - jaIncluida)
            throw new DadoInvalidoException(
                $"A quantidade total de cada item deve estar entre 1 e {QuantidadeMaxima}.");
    }

    private void Remover<T>(List<T> linhas, Predicate<T> criterio)
    {
        ExigirItensEditaveis();
        if (linhas.RemoveAll(criterio) == 0)
            throw new RegraDeNegocioException("O item não está na ordem de serviço.");
        Revisao++;
    }
}
