using Oficina.Domain.Comum;

namespace Oficina.Domain.Atendimento;

public sealed record OrdemServicoAberta(Guid OrdemServicoId, DateTimeOffset OcorridoEm) : IEventoDominio;

public sealed record DiagnosticoIniciado(Guid OrdemServicoId, DateTimeOffset OcorridoEm) : IEventoDominio;

public sealed record OrcamentoGerado(Guid OrdemServicoId, int Numero, decimal Total, DateTimeOffset OcorridoEm)
    : IEventoDominio;

public sealed record OrcamentoAprovado(Guid OrdemServicoId, int Numero, DateTimeOffset OcorridoEm) : IEventoDominio;

public sealed record OrcamentoRejeitado(Guid OrdemServicoId, int Numero, DateTimeOffset OcorridoEm) : IEventoDominio;

public sealed record OrdemServicoEncerradaSemExecucao(Guid OrdemServicoId, DateTimeOffset OcorridoEm)
    : IEventoDominio;

public sealed record OrdemServicoFinalizada(Guid OrdemServicoId, DateTimeOffset OcorridoEm) : IEventoDominio;

public sealed record VeiculoEntregue(Guid OrdemServicoId, DateTimeOffset OcorridoEm) : IEventoDominio;
