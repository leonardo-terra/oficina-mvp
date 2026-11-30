using Microsoft.Extensions.Logging;
using Oficina.Application.Atendimento;

namespace Oficina.Infrastructure.Notificacoes;

/// <summary>Adaptador do MVP. Não registra documento, e-mail nem o código de acompanhamento.</summary>
internal sealed class NotificadorLog(ILogger<NotificadorLog> log) : INotificadorCliente
{
    public Task OrcamentoDisponivelAsync(Guid ordemServicoId, CancellationToken ct)
    {
        log.LogInformation("Orçamento disponível para aprovação na OS {OrdemServicoId}", ordemServicoId);
        return Task.CompletedTask;
    }
}
