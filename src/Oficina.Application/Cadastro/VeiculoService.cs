using Oficina.Application.Comum;
using Oficina.Domain.Cadastro;
using Oficina.Domain.Comum;

namespace Oficina.Application.Cadastro;

public sealed class VeiculoService(
    IVeiculoRepository veiculos, IClienteRepository clientes, IUnitOfWork uow, TimeProvider relogio)
{
    private int AnoAtual => relogio.GetUtcNow().Year;

    public async Task<VeiculoDto> CriarAsync(VeiculoRequest pedido, CancellationToken ct)
    {
        var clienteId = pedido.ClienteId ?? throw new DadoInvalidoException("ClienteId é obrigatório.");
        var veiculo = Veiculo.Criar(
            clienteId, Placa.Criar(pedido.Placa), pedido.Marca!, pedido.Modelo!, Exigir(pedido.Ano), AnoAtual);

        if (await clientes.ObterAsync(clienteId, ct) is null)
            throw new NaoEncontradoException("Cliente não encontrado.");
        if (await veiculos.ObterPorPlacaAsync(veiculo.Placa, ct) is not null)
            throw new ConflitoException("Já existe um veículo com esta placa.");

        veiculos.Adicionar(veiculo);
        await uow.SalvarAsync(ct);
        return VeiculoDto.De(veiculo);
    }

    public async Task<VeiculoDto> ObterAsync(Guid id, CancellationToken ct) =>
        VeiculoDto.De(await CarregarAsync(id, ct));

    public async Task<Pagina<VeiculoDto>> ListarAsync(Guid? clienteId, int pagina, int tamanho, CancellationToken ct)
    {
        Paginacao.Validar(pagina, tamanho);
        return (await veiculos.ListarAsync(clienteId, pagina, tamanho, ct)).Converter(VeiculoDto.De);
    }

    public async Task<VeiculoDto> AtualizarAsync(Guid id, AtualizarVeiculoRequest pedido, CancellationToken ct)
    {
        var veiculo = await CarregarAsync(id, ct);
        veiculo.Atualizar(pedido.Marca!, pedido.Modelo!, Exigir(pedido.Ano), AnoAtual);
        await uow.SalvarAsync(ct);
        return VeiculoDto.De(veiculo);
    }

    public async Task ExcluirAsync(Guid id, CancellationToken ct)
    {
        veiculos.Remover(await CarregarAsync(id, ct));
        await uow.SalvarAsync(ct);
    }

    private static int Exigir(int? ano) => ano ?? throw new DadoInvalidoException("Ano é obrigatório.");

    private async Task<Veiculo> CarregarAsync(Guid id, CancellationToken ct) =>
        await veiculos.ObterAsync(id, ct) ?? throw new NaoEncontradoException("Veículo não encontrado.");
}
