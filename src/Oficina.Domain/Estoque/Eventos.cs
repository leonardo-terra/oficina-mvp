using Oficina.Domain.Comum;

namespace Oficina.Domain.Estoque;

public sealed record EstoqueEntradaRegistrada(Guid ItemEstoqueId, int Quantidade, DateTimeOffset OcorridoEm)
    : IEventoDominio;

public sealed record EstoqueBaixado(
    Guid ItemEstoqueId, Guid OrdemServicoId, int Quantidade, int SaldoResultante, DateTimeOffset OcorridoEm)
    : IEventoDominio;

public sealed record EstoqueAjustado(Guid ItemEstoqueId, int NovoSaldo, string Motivo, DateTimeOffset OcorridoEm)
    : IEventoDominio;
