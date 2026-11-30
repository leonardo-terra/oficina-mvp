namespace Oficina.Domain.Comum;

public abstract class Entidade
{
    public Guid Id { get; protected set; } = Guid.CreateVersion7();
}
