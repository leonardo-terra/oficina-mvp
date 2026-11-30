using Oficina.Domain.Comum;

namespace Oficina.Domain.Estoque;

public enum TipoMovimentacao
{
    Entrada,
    Saida,
    Ajuste,
}

public sealed class MovimentacaoEstoque : Entidade
{
    private MovimentacaoEstoque()
    {
    }

    internal MovimentacaoEstoque(
        Guid itemEstoqueId, TipoMovimentacao tipo, int quantidade, int saldoResultante, Guid? ordemServicoId,
        string? motivo, DateTimeOffset ocorridaEm)
    {
        ItemEstoqueId = itemEstoqueId;
        Tipo = tipo;
        Quantidade = quantidade;
        SaldoResultante = saldoResultante;
        OrdemServicoId = ordemServicoId;
        Motivo = motivo;
        OcorridaEm = ocorridaEm;
    }

    public Guid ItemEstoqueId { get; private set; }

    public TipoMovimentacao Tipo { get; private set; }

    public int Quantidade { get; private set; }

    public int SaldoResultante { get; private set; }

    public Guid? OrdemServicoId { get; private set; }

    public string? Motivo { get; private set; }

    public DateTimeOffset OcorridaEm { get; private set; }
}
