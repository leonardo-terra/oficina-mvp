using Oficina.Application.Comum;
using Oficina.Domain.Atendimento;

namespace Oficina.Application.Atendimento;

/// <summary>Porta de saída para avisar o cliente. No MVP, o orçamento fica disponível na API pública.</summary>
public interface INotificadorCliente
{
    Task OrcamentoDisponivelAsync(Guid ordemServicoId, CancellationToken ct);
}

/// <summary>Política: quando um orçamento é gerado, o cliente é avisado.</summary>
public sealed class NotificarOrcamentoGerado(INotificadorCliente notificador) : IManipuladorEvento<OrcamentoGerado>
{
    public Task TratarAsync(OrcamentoGerado evento, CancellationToken ct) =>
        notificador.OrcamentoDisponivelAsync(evento.OrdemServicoId, ct);
}
