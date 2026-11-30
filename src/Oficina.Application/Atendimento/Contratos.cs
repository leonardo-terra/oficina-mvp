using Oficina.Domain.Atendimento;

namespace Oficina.Application.Atendimento;

public sealed record AbrirOsRequest(
    string? DocumentoCliente,
    VeiculoOsDto? Veiculo,
    IReadOnlyList<ItemSolicitadoDto>? Servicos,
    IReadOnlyList<ItemSolicitadoDto>? Pecas);

/// <summary>Marca, modelo e ano só são exigidos quando a placa ainda não está cadastrada.</summary>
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
    int Numero, SituacaoOrcamento Situacao, decimal Total, IReadOnlyList<LinhaOrcamentoDto> Linhas)
{
    public static OrcamentoDto De(Orcamento o) => new(
        o.Numero,
        o.Situacao,
        o.Total.Valor,
        [.. o.Linhas.Select(l => new LinhaOrcamentoDto(
            l.Tipo, l.Descricao, l.Quantidade, l.PrecoUnitario.Valor, l.Subtotal.Valor))]);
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
