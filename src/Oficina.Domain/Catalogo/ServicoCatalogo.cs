using Oficina.Domain.Comum;

namespace Oficina.Domain.Catalogo;

public sealed class ServicoCatalogo : AgregadoRaiz
{
    private const int TamanhoMaximoDescricao = 500;

    private ServicoCatalogo()
    {
    }

    public string Nome { get; private set; } = "";

    public string Descricao { get; private set; } = "";

    public Dinheiro Preco { get; private set; } = Dinheiro.Zero;

    public static ServicoCatalogo Criar(string nome, string descricao, Dinheiro preco)
    {
        var servico = new ServicoCatalogo();
        servico.Atualizar(nome, descricao, preco);
        return servico;
    }

    public void Atualizar(string nome, string descricao, Dinheiro preco)
    {
        var nomeValido = Texto.Obrigatorio(nome, "Nome", 100);
        var descricaoValida = Texto.Opcional(descricao, "Descrição", TamanhoMaximoDescricao);

        Nome = nomeValido;
        Descricao = descricaoValida;
        Preco = preco;
    }
}
