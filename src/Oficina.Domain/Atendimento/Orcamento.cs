using Oficina.Domain.Comum;

namespace Oficina.Domain.Atendimento;

public enum SituacaoOrcamento
{
    Pendente,
    Aprovado,
    Rejeitado,
}

public enum TipoLinha
{
    Servico,
    Peca,
}

/// <summary>
/// Fotografia das linhas da OS quando o diagnóstico é concluído. O preço de cada linha é o que
/// foi copiado quando o item entrou na OS; mudanças posteriores no catálogo não o alteram.
/// </summary>
public sealed class Orcamento : Entidade
{
    private readonly List<LinhaOrcamento> _linhas = [];

    private Orcamento()
    {
    }

    public Guid OrdemServicoId { get; private set; }

    public int Numero { get; private set; }

    public Dinheiro Total { get; private set; } = Dinheiro.Zero;

    public SituacaoOrcamento Situacao { get; private set; }

    public DateTimeOffset GeradoEm { get; private set; }

    public DateTimeOffset? DecididoEm { get; private set; }

    public string? MotivoRejeicao { get; private set; }

    public IReadOnlyCollection<LinhaOrcamento> Linhas => _linhas;

    internal static Orcamento Gerar(
        Guid ordemServicoId,
        int numero,
        IEnumerable<(TipoLinha Tipo, Guid ReferenciaId, string Descricao, int Quantidade, Dinheiro Preco)> itens,
        DateTimeOffset agora)
    {
        var orcamento = new Orcamento { OrdemServicoId = ordemServicoId, Numero = numero, GeradoEm = agora };
        foreach (var item in itens)
        {
            var linha = new LinhaOrcamento(
                orcamento.Id, item.Tipo, item.ReferenciaId, item.Descricao, item.Quantidade, item.Preco);
            orcamento._linhas.Add(linha);
            orcamento.Total += linha.Subtotal;
        }

        return orcamento;
    }

    internal void Aprovar(DateTimeOffset agora)
    {
        Situacao = SituacaoOrcamento.Aprovado;
        DecididoEm = agora;
    }

    internal void Rejeitar(string? motivo, DateTimeOffset agora)
    {
        Situacao = SituacaoOrcamento.Rejeitado;
        MotivoRejeicao = motivo;
        DecididoEm = agora;
    }
}

public sealed class LinhaOrcamento : Entidade
{
    private LinhaOrcamento()
    {
    }

    internal LinhaOrcamento(
        Guid orcamentoId, TipoLinha tipo, Guid referenciaId, string descricao, int quantidade, Dinheiro preco)
    {
        OrcamentoId = orcamentoId;
        Tipo = tipo;
        ReferenciaId = referenciaId;
        Descricao = descricao;
        Quantidade = quantidade;
        PrecoUnitario = preco;
    }

    public Guid OrcamentoId { get; private set; }

    public TipoLinha Tipo { get; private set; }

    public Guid ReferenciaId { get; private set; }

    public string Descricao { get; private set; } = "";

    public int Quantidade { get; private set; }

    public Dinheiro PrecoUnitario { get; private set; } = Dinheiro.Zero;

    public Dinheiro Subtotal => PrecoUnitario * Quantidade;
}
