using Oficina.Domain.Comum;

namespace Oficina.Domain.Cadastro;

public sealed class Cliente : AgregadoRaiz
{
    private Cliente()
    {
    }

    public string Nome { get; private set; } = "";

    public Documento Documento { get; private set; } = null!;

    public Email Email { get; private set; } = null!;

    public string Telefone { get; private set; } = "";

    public static Cliente Criar(string nome, Documento documento, Email email, string telefone)
    {
        var cliente = new Cliente { Documento = documento };
        cliente.Atualizar(nome, email, telefone);
        return cliente;
    }

    public void Atualizar(string nome, Email email, string telefone)
    {
        // Valida tudo antes de alterar qualquer campo.
        var nomeValido = Texto.Obrigatorio(nome, "Nome", 150);
        var telefoneValido = Texto.Obrigatorio(telefone, "Telefone", 20);

        Nome = nomeValido;
        Email = email;
        Telefone = telefoneValido;
    }
}
