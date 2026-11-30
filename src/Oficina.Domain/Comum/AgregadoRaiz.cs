namespace Oficina.Domain.Comum;

public abstract class AgregadoRaiz : Entidade
{
    private readonly List<IEventoDominio> _eventos = [];

    public IReadOnlyList<IEventoDominio> Eventos => _eventos;

    protected void RegistrarEvento(IEventoDominio evento) => _eventos.Add(evento);

    public void LimparEventos() => _eventos.Clear();
}
