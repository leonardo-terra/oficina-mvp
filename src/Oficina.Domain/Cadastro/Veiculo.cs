using Oficina.Domain.Comum;

namespace Oficina.Domain.Cadastro;

public sealed class Veiculo : AgregadoRaiz
{
    private const int AnoMinimo = 1900;

    private Veiculo()
    {
    }

    public Guid ClienteId { get; private set; }

    public Placa Placa { get; private set; } = null!;

    public string Marca { get; private set; } = "";

    public string Modelo { get; private set; } = "";

    public int Ano { get; private set; }

    public static Veiculo Criar(Guid clienteId, Placa placa, string marca, string modelo, int ano, int anoAtual)
    {
        var veiculo = new Veiculo { ClienteId = clienteId, Placa = placa };
        veiculo.Atualizar(marca, modelo, ano, anoAtual);
        return veiculo;
    }

    public void Atualizar(string marca, string modelo, int ano, int anoAtual)
    {
        var marcaValida = Texto.Obrigatorio(marca, "Marca", 60);
        var modeloValido = Texto.Obrigatorio(modelo, "Modelo", 60);
        if (ano < AnoMinimo || ano > anoAtual + 1)
            throw new DadoInvalidoException($"Ano deve estar entre {AnoMinimo} e {anoAtual + 1}.");

        Marca = marcaValida;
        Modelo = modeloValido;
        Ano = ano;
    }
}
