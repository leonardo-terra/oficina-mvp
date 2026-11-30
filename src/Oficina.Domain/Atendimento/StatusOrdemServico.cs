namespace Oficina.Domain.Atendimento;

public enum StatusOrdemServico
{
    Recebida,
    EmDiagnostico,
    AguardandoAprovacao,
    EmExecucao,
    Finalizada,
    Entregue,
}

public static class StatusOrdemServicoExtensoes
{
    /// <summary>Texto do status como está no enunciado.</summary>
    public static string Descricao(this StatusOrdemServico status) => status switch
    {
        StatusOrdemServico.Recebida => "Recebida",
        StatusOrdemServico.EmDiagnostico => "Em diagnóstico",
        StatusOrdemServico.AguardandoAprovacao => "Aguardando aprovação",
        StatusOrdemServico.EmExecucao => "Em execução",
        StatusOrdemServico.Finalizada => "Finalizada",
        StatusOrdemServico.Entregue => "Entregue",
        _ => throw new ArgumentOutOfRangeException(nameof(status)),
    };
}
