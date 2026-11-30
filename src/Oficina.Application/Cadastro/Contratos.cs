using Oficina.Application.Comum;
using Oficina.Domain.Cadastro;

namespace Oficina.Application.Cadastro;

/// <param name="Nome" example="Maria da Silva">Nome ou razão social.</param>
/// <param name="Documento" example="529.982.247-25">CPF ou CNPJ, com ou sem máscara.</param>
/// <param name="Email" example="maria@exemplo.com">E-mail.</param>
/// <param name="Telefone" example="11999990000">Telefone.</param>
public sealed record ClienteRequest(string? Nome, string? Documento, string? Email, string? Telefone);

public sealed record AtualizarClienteRequest(string? Nome, string? Email, string? Telefone);

public sealed record ConsultaClienteRequest(string? Documento);

public sealed record ClienteDto(
    Guid Id, string Nome, string Documento, TipoDocumento TipoDocumento, string Email, string Telefone)
{
    public static ClienteDto De(Cliente c) =>
        new(c.Id, c.Nome, c.Documento.Valor, c.Documento.Tipo, c.Email.Valor, c.Telefone);
}

public sealed record VeiculoRequest(Guid? ClienteId, string? Placa, string? Marca, string? Modelo, int? Ano);

public sealed record AtualizarVeiculoRequest(string? Marca, string? Modelo, int? Ano);

public sealed record VeiculoDto(Guid Id, Guid ClienteId, string Placa, string Marca, string Modelo, int Ano)
{
    public static VeiculoDto De(Veiculo v) => new(v.Id, v.ClienteId, v.Placa.Valor, v.Marca, v.Modelo, v.Ano);
}

public interface IClienteRepository
{
    Task<Cliente?> ObterAsync(Guid id, CancellationToken ct);

    Task<Cliente?> ObterPorDocumentoAsync(Documento documento, CancellationToken ct);

    Task<Pagina<Cliente>> ListarAsync(int pagina, int tamanho, CancellationToken ct);

    void Adicionar(Cliente cliente);

    void Remover(Cliente cliente);
}

public interface IVeiculoRepository
{
    Task<Veiculo?> ObterAsync(Guid id, CancellationToken ct);

    Task<Veiculo?> ObterPorPlacaAsync(Placa placa, CancellationToken ct);

    Task<Pagina<Veiculo>> ListarAsync(Guid? clienteId, int pagina, int tamanho, CancellationToken ct);

    void Adicionar(Veiculo veiculo);

    void Remover(Veiculo veiculo);
}
