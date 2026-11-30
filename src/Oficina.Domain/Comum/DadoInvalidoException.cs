namespace Oficina.Domain.Comum;

/// <summary>Entrada mal formada ou fora da faixa aceita.</summary>
public sealed class DadoInvalidoException(string mensagem) : Exception(mensagem);
