using Oficina.Domain.Comum;

namespace Oficina.Domain.Atendimento;

/// <summary>Serviço incluído na OS, com descrição e preço copiados do catálogo.</summary>
public sealed class LinhaServico : Entidade
{
    private LinhaServico()
    {
    }

    internal LinhaServico(Guid ordemServicoId, Guid servicoId, string descricao, int quantidade, Dinheiro preco)
    {
        OrdemServicoId = ordemServicoId;
        ServicoId = servicoId;
        Descricao = descricao;
        Quantidade = quantidade;
        PrecoUnitario = preco;
    }

    public Guid OrdemServicoId { get; private set; }

    public Guid ServicoId { get; private set; }

    public string Descricao { get; private set; } = "";

    public int Quantidade { get; private set; }

    public Dinheiro PrecoUnitario { get; private set; } = Dinheiro.Zero;

    internal void Somar(int quantidade) => Quantidade += quantidade;
}

/// <summary>Peça ou insumo incluído na OS, com descrição e preço copiados do estoque.</summary>
public sealed class LinhaPeca : Entidade
{
    private LinhaPeca()
    {
    }

    internal LinhaPeca(Guid ordemServicoId, Guid itemEstoqueId, string descricao, int quantidade, Dinheiro preco)
    {
        OrdemServicoId = ordemServicoId;
        ItemEstoqueId = itemEstoqueId;
        Descricao = descricao;
        Quantidade = quantidade;
        PrecoUnitario = preco;
    }

    public Guid OrdemServicoId { get; private set; }

    public Guid ItemEstoqueId { get; private set; }

    public string Descricao { get; private set; } = "";

    public int Quantidade { get; private set; }

    public Dinheiro PrecoUnitario { get; private set; } = Dinheiro.Zero;

    internal void Somar(int quantidade) => Quantidade += quantidade;
}

public sealed class HistoricoStatus : Entidade
{
    private HistoricoStatus()
    {
    }

    internal HistoricoStatus(Guid ordemServicoId, int sequencia, StatusOrdemServico status, DateTimeOffset ocorridoEm)
    {
        OrdemServicoId = ordemServicoId;
        Sequencia = sequencia;
        Status = status;
        OcorridoEm = ocorridoEm;
    }

    public Guid OrdemServicoId { get; private set; }

    public int Sequencia { get; private set; }

    public StatusOrdemServico Status { get; private set; }

    public DateTimeOffset OcorridoEm { get; private set; }
}
