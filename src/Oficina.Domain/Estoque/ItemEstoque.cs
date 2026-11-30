using Oficina.Domain.Comum;

namespace Oficina.Domain.Estoque;

public enum TipoItem
{
    Peca,
    Insumo,
}

/// <summary>Peça ou insumo com saldo controlado. O saldo nunca fica negativo.</summary>
public sealed class ItemEstoque : AgregadoRaiz
{
    public const int QuantidadeMaxima = 1000;
    public const int SaldoMaximo = 1_000_000;

    private readonly List<MovimentacaoEstoque> _movimentacoes = [];

    private ItemEstoque()
    {
    }

    public string Codigo { get; private set; } = "";

    public string Nome { get; private set; } = "";

    public TipoItem Tipo { get; private set; }

    public Dinheiro Preco { get; private set; } = Dinheiro.Zero;

    public int Saldo { get; private set; }

    /// <summary>
    /// Movimentações criadas nesta instância. O histórico completo é lido pelo repositório,
    /// para que operações de estoque não carreguem todo o passado do item.
    /// </summary>
    public IReadOnlyCollection<MovimentacaoEstoque> Movimentacoes => _movimentacoes;

    public static ItemEstoque Criar(
        string codigo, string nome, TipoItem tipo, Dinheiro preco, int saldoInicial, DateTimeOffset agora)
    {
        var item = new ItemEstoque { Codigo = NormalizarCodigo(codigo) };
        item.Atualizar(nome, tipo, preco);
        ValidarSaldo(saldoInicial);
        if (saldoInicial > 0)
            item.Movimentar(TipoMovimentacao.Entrada, saldoInicial, saldoInicial, null, "Saldo inicial", agora);
        return item;
    }

    public static string NormalizarCodigo(string? codigo) =>
        Texto.Obrigatorio(codigo, "Código", 30).ToUpperInvariant();

    public void Atualizar(string nome, TipoItem tipo, Dinheiro preco)
    {
        var nomeValido = Texto.Obrigatorio(nome, "Nome", 150);
        if (!Enum.IsDefined(tipo))
            throw new DadoInvalidoException("Tipo deve ser Peca ou Insumo.");

        Nome = nomeValido;
        Tipo = tipo;
        Preco = preco;
    }

    public void RegistrarEntrada(int quantidade, DateTimeOffset agora)
    {
        ValidarQuantidade(quantidade);
        ValidarSaldo(Saldo + quantidade);

        Movimentar(TipoMovimentacao.Entrada, quantidade, Saldo + quantidade, null, null, agora);
        RegistrarEvento(new EstoqueEntradaRegistrada(Id, quantidade, agora));
    }

    public void Baixar(int quantidade, Guid ordemServicoId, DateTimeOffset agora)
    {
        ValidarQuantidade(quantidade);
        if (quantidade > Saldo)
            throw new RegraDeNegocioException($"Saldo insuficiente de {Codigo}: há {Saldo}, pedido {quantidade}.");

        Movimentar(TipoMovimentacao.Saida, quantidade, Saldo - quantidade, ordemServicoId, null, agora);
        RegistrarEvento(new EstoqueBaixado(Id, ordemServicoId, quantidade, Saldo, agora));
    }

    public void Ajustar(int novoSaldo, string motivo, DateTimeOffset agora)
    {
        ValidarSaldo(novoSaldo);
        var motivoValido = Texto.Obrigatorio(motivo, "Motivo", 200);

        Movimentar(TipoMovimentacao.Ajuste, Math.Abs(novoSaldo - Saldo), novoSaldo, null, motivoValido, agora);
        RegistrarEvento(new EstoqueAjustado(Id, novoSaldo, motivoValido, agora));
    }

    private static void ValidarQuantidade(int quantidade)
    {
        if (quantidade is < 1 or > QuantidadeMaxima)
            throw new DadoInvalidoException($"A quantidade deve estar entre 1 e {QuantidadeMaxima}.");
    }

    private static void ValidarSaldo(int saldo)
    {
        if (saldo is < 0 or > SaldoMaximo)
            throw new DadoInvalidoException($"O saldo deve estar entre 0 e {SaldoMaximo}.");
    }

    private void Movimentar(
        TipoMovimentacao tipo, int quantidade, int saldoResultante, Guid? ordemServicoId, string? motivo,
        DateTimeOffset agora)
    {
        Saldo = saldoResultante;
        _movimentacoes.Add(new MovimentacaoEstoque(Id, tipo, quantidade, saldoResultante, ordemServicoId, motivo, agora));
    }
}
