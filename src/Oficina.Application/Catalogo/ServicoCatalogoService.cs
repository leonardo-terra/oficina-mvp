using Oficina.Application.Comum;
using Oficina.Domain.Catalogo;
using Oficina.Domain.Comum;

namespace Oficina.Application.Catalogo;

public sealed record ServicoRequest(string? Nome, string? Descricao, decimal? Preco);

public sealed record ServicoDto(Guid Id, string Nome, string Descricao, decimal Preco)
{
    public static ServicoDto De(ServicoCatalogo s) => new(s.Id, s.Nome, s.Descricao, s.Preco.Valor);
}

public interface IServicoCatalogoRepository
{
    Task<ServicoCatalogo?> ObterAsync(Guid id, CancellationToken ct);

    Task<bool> ExisteNomeAsync(string nome, Guid? exceto, CancellationToken ct);

    Task<Pagina<ServicoCatalogo>> ListarAsync(int pagina, int tamanho, CancellationToken ct);

    void Adicionar(ServicoCatalogo servico);

    void Remover(ServicoCatalogo servico);
}

public sealed class ServicoCatalogoService(IServicoCatalogoRepository servicos, IUnitOfWork uow)
{
    public async Task<ServicoDto> CriarAsync(ServicoRequest pedido, CancellationToken ct)
    {
        var servico = ServicoCatalogo.Criar(pedido.Nome!, pedido.Descricao!, Preco(pedido.Preco));
        await GarantirNomeLivreAsync(servico.Nome, null, ct);

        servicos.Adicionar(servico);
        await uow.SalvarAsync(ct);
        return ServicoDto.De(servico);
    }

    public async Task<ServicoDto> ObterAsync(Guid id, CancellationToken ct) => ServicoDto.De(await CarregarAsync(id, ct));

    public async Task<Pagina<ServicoDto>> ListarAsync(int pagina, int tamanho, CancellationToken ct)
    {
        Paginacao.Validar(pagina, tamanho);
        return (await servicos.ListarAsync(pagina, tamanho, ct)).Converter(ServicoDto.De);
    }

    public async Task<ServicoDto> AtualizarAsync(Guid id, ServicoRequest pedido, CancellationToken ct)
    {
        var servico = await CarregarAsync(id, ct);
        var preco = Preco(pedido.Preco);
        // Valida antes de consultar: o texto bruto não pode chegar ao banco.
        await GarantirNomeLivreAsync(Texto.Obrigatorio(pedido.Nome, "Nome", 100), id, ct);

        servico.Atualizar(pedido.Nome!, pedido.Descricao!, preco);
        await uow.SalvarAsync(ct);
        return ServicoDto.De(servico);
    }

    public async Task ExcluirAsync(Guid id, CancellationToken ct)
    {
        servicos.Remover(await CarregarAsync(id, ct));
        await uow.SalvarAsync(ct);
    }

    private static Dinheiro Preco(decimal? preco) =>
        Dinheiro.De(preco ?? throw new DadoInvalidoException("Preço é obrigatório."));

    private async Task GarantirNomeLivreAsync(string nome, Guid? exceto, CancellationToken ct)
    {
        if (await servicos.ExisteNomeAsync(nome, exceto, ct))
            throw new ConflitoException("Já existe um serviço com este nome.");
    }

    private async Task<ServicoCatalogo> CarregarAsync(Guid id, CancellationToken ct) =>
        await servicos.ObterAsync(id, ct) ?? throw new NaoEncontradoException("Serviço não encontrado.");
}
