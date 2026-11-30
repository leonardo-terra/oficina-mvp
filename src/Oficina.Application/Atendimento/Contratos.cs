using Oficina.Domain.Atendimento;

namespace Oficina.Application.Atendimento;

/// <param name="DocumentoCliente" example="529.982.247-25">CPF ou CNPJ de um cliente já cadastrado.</param>
/// <param name="Veiculo">Veículo do atendimento.</param>
/// <param name="Servicos">Serviços solicitados (opcional).</param>
/// <param name="Pecas">Peças e insumos necessários (opcional).</param>
public sealed record AbrirOsRequest(
    string? DocumentoCliente,
    VeiculoOsDto? Veiculo,
    IReadOnlyList<ItemSolicitadoDto>? Servicos,
    IReadOnlyList<ItemSolicitadoDto>? Pecas);

/// <summary>Marca, modelo e ano só são exigidos quando a placa ainda não está cadastrada.</summary>
/// <param name="Placa" example="ABC1D23">Padrão antigo ou Mercosul.</param>
/// <param name="Marca" example="Fiat">Marca.</param>
/// <param name="Modelo" example="Uno">Modelo.</param>
/// <param name="Ano" example="2020">Ano de fabricação.</param>
public sealed record VeiculoOsDto(string? Placa, string? Marca, string? Modelo, int? Ano);

public sealed record ItemSolicitadoDto(Guid Id, int Quantidade);

public sealed record AberturaOsDto(Guid Id, StatusOrdemServico Status, string CodigoAcompanhamento);

public sealed record LinhaDto(Guid Id, string Descricao, int Quantidade, decimal PrecoUnitario);

public sealed record OsItensDto(
    Guid Id, StatusOrdemServico Status, IReadOnlyList<LinhaDto> Servicos, IReadOnlyList<LinhaDto> Pecas)
{
    public static OsItensDto De(OrdemServico os) => new(
        os.Id,
        os.Status,
        [.. os.Servicos.Select(l => new LinhaDto(l.ServicoId, l.Descricao, l.Quantidade, l.PrecoUnitario.Valor))],
        [.. os.Pecas.Select(l => new LinhaDto(l.ItemEstoqueId, l.Descricao, l.Quantidade, l.PrecoUnitario.Valor))]);
}

public sealed record OrcamentoDto(
    int Numero,
    SituacaoOrcamento Situacao,
    decimal Total,
    IReadOnlyList<LinhaOrcamentoDto> Linhas,
    DateTimeOffset GeradoEm,
    DateTimeOffset? DecididoEm,
    string? MotivoRejeicao)
{
    public static OrcamentoDto De(Orcamento o) => new(
        o.Numero,
        o.Situacao,
        o.Total.Valor,
        [.. o.Linhas.Select(l => new LinhaOrcamentoDto(
            l.Tipo, l.Descricao, l.Quantidade, l.PrecoUnitario.Valor, l.Subtotal.Valor))],
        o.GeradoEm,
        o.DecididoEm,
        o.MotivoRejeicao);
}

public sealed record LinhaOrcamentoDto(
    TipoLinha Tipo, string Descricao, int Quantidade, decimal PrecoUnitario, decimal Subtotal);

public interface IOrdemServicoRepository
{
    /// <summary>Carrega o agregado inteiro.</summary>
    Task<OrdemServico?> ObterAsync(Guid id, CancellationToken ct);

    Task<OrdemServico?> ObterPorCodigoAsync(string codigo, CancellationToken ct);

    void Adicionar(OrdemServico os);
}
