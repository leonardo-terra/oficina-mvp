namespace Oficina.Domain.Comum;

/// <summary>Operação válida na forma, mas proibida pelo estado atual do domínio.</summary>
public sealed class RegraDeNegocioException(string mensagem) : Exception(mensagem);
