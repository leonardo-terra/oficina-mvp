using Oficina.Application.Comum;
using Oficina.Domain.Cadastro;

namespace Oficina.Application.Cadastro;

public sealed class ClienteService(IClienteRepository clientes, IUnitOfWork uow)
{
    public async Task<ClienteDto> CriarAsync(ClienteRequest pedido, CancellationToken ct)
    {
        var documento = Documento.Criar(pedido.Documento);
        var cliente = Cliente.Criar(pedido.Nome!, documento, Email.Criar(pedido.Email), pedido.Telefone!);

        if (await clientes.ObterPorDocumentoAsync(documento, ct) is not null)
            throw new ConflitoException("Já existe um cliente com este documento.");

        clientes.Adicionar(cliente);
        await uow.SalvarAsync(ct);
        return ClienteDto.De(cliente);
    }

    public async Task<ClienteDto> ObterAsync(Guid id, CancellationToken ct) =>
        ClienteDto.De(await CarregarAsync(id, ct));

    public async Task<ClienteDto> ConsultarPorDocumentoAsync(string? documento, CancellationToken ct) =>
        ClienteDto.De(await clientes.ObterPorDocumentoAsync(Documento.Criar(documento), ct)
            ?? throw new NaoEncontradoException("Cliente não encontrado."));

    public async Task<Pagina<ClienteDto>> ListarAsync(int pagina, int tamanho, CancellationToken ct)
    {
        Paginacao.Validar(pagina, tamanho);
        return (await clientes.ListarAsync(pagina, tamanho, ct)).Converter(ClienteDto.De);
    }

    public async Task<ClienteDto> AtualizarAsync(Guid id, AtualizarClienteRequest pedido, CancellationToken ct)
    {
        var cliente = await CarregarAsync(id, ct);
        cliente.Atualizar(pedido.Nome!, Email.Criar(pedido.Email), pedido.Telefone!);
        await uow.SalvarAsync(ct);
        return ClienteDto.De(cliente);
    }

    public async Task ExcluirAsync(Guid id, CancellationToken ct)
    {
        clientes.Remover(await CarregarAsync(id, ct));
        await uow.SalvarAsync(ct);
    }

    private async Task<Cliente> CarregarAsync(Guid id, CancellationToken ct) =>
        await clientes.ObterAsync(id, ct) ?? throw new NaoEncontradoException("Cliente não encontrado.");
}
