using Oficina.Domain.Atendimento;
using Oficina.Domain.Catalogo;
using Oficina.Domain.Comum;
using Oficina.Domain.Estoque;

namespace Oficina.UnitTests.Atendimento;

internal static class Cenarios
{
    public static readonly DateTimeOffset Agora = new(2026, 12, 1, 12, 0, 0, TimeSpan.Zero);

    public static ServicoCatalogo Servico(decimal preco) =>
        ServicoCatalogo.Criar("Troca de óleo", "", Dinheiro.De(preco));

    public static ItemEstoque Peca(decimal preco, int saldo) => ItemEstoque.Criar(
        "P-" + Guid.NewGuid().ToString("N")[..8], "Filtro", TipoItem.Peca, Dinheiro.De(preco), saldo, Agora);

    public static OrdemServico NovaOs() => OrdemServico.Abrir(Guid.NewGuid(), Guid.NewGuid(), Agora);

    public static OrdemServico NovaOsEmDiagnostico()
    {
        var os = NovaOs();
        os.IniciarDiagnostico(Agora);
        return os;
    }

    /// <summary>Leva uma OS nova até o status pedido pelo caminho feliz.</summary>
    public static OrdemServico OsEm(StatusOrdemServico status)
    {
        var os = NovaOs();
        os.AdicionarServico(Servico(100m), 1);
        Action[] passos =
        [
            () => os.IniciarDiagnostico(Agora),
            () => os.GerarOrcamento(Agora),
            () => os.AprovarOrcamento(Agora),
            () => os.Finalizar(Agora),
            () => os.RegistrarEntrega(Agora),
        ];
        foreach (var passo in passos.Take((int)status))
            passo();
        return os;
    }
}
