using System.Text.RegularExpressions;
using Oficina.Application.Cadastro;
using Oficina.Application.Comum;
using Oficina.Application.Estoque;
using Oficina.Domain.Atendimento;
using Oficina.Domain.Cadastro;

namespace Oficina.Application.Atendimento;

public sealed record AprovacaoRequest(string? Documento);

public sealed record RejeicaoRequest(string? Documento, string? Motivo);

public sealed record LinhaPublicaDto(string Descricao, int Quantidade, decimal PrecoUnitario, decimal Subtotal);

public sealed record OrcamentoPublicoDto(
    int Numero, string Situacao, decimal Total, IReadOnlyList<LinhaPublicaDto> Linhas);

public sealed record HistoricoPublicoDto(string Status, DateTimeOffset OcorridoEm);

/// <summary>O que o cliente vê: sem dados pessoais e sem identificadores internos.</summary>
public sealed record AcompanhamentoDto(
    string Status, string Placa, OrcamentoPublicoDto? Orcamento, IReadOnlyList<HistoricoPublicoDto> Historico);

/// <summary>Casos de uso do cliente. O código de acompanhamento é a credencial de acesso.</summary>
public sealed partial class AcompanhamentoService(
    IOrdemServicoRepository ordens,
    IClienteRepository clientes,
    IVeiculoRepository veiculos,
    IItemEstoqueRepository estoque,
    IUnitOfWork uow,
    TimeProvider relogio)
{
    // A mesma mensagem para código e documento errados não revela qual dos dois falhou.
    private const string NaoEncontrada = "Ordem de serviço não encontrada.";

    public async Task<AcompanhamentoDto> ConsultarAsync(string? codigo, CancellationToken ct) =>
        await MontarAsync(await CarregarAsync(codigo, ct), ct);

    /// <summary>Aprova e baixa o estoque em uma única gravação: ou tudo, ou nada.</summary>
    public async Task<AcompanhamentoDto> AprovarAsync(string? codigo, AprovacaoRequest pedido, CancellationToken ct)
    {
        var os = await CarregarDoClienteAsync(codigo, pedido.Documento, ct);
        var agora = relogio.GetUtcNow();

        os.AprovarOrcamento(agora);

        var itens = (await estoque.ObterVariosAsync([.. os.Pecas.Select(l => l.ItemEstoqueId)], ct))
            .ToDictionary(i => i.Id);
        foreach (var linha in os.Pecas)
            itens[linha.ItemEstoqueId].Baixar(linha.Quantidade, os.Id, agora);

        await uow.SalvarAsync(ct);
        return await MontarAsync(os, ct);
    }

    public async Task<AcompanhamentoDto> RejeitarAsync(string? codigo, RejeicaoRequest pedido, CancellationToken ct)
    {
        var os = await CarregarDoClienteAsync(codigo, pedido.Documento, ct);

        os.RejeitarOrcamento(pedido.Motivo, relogio.GetUtcNow());

        await uow.SalvarAsync(ct);
        return await MontarAsync(os, ct);
    }

    private async Task<OrdemServico> CarregarAsync(string? codigo, CancellationToken ct)
    {
        var normalizado = (codigo ?? "").ToLowerInvariant();
        var os = FormatoCodigo().IsMatch(normalizado) ? await ordens.ObterPorCodigoAsync(normalizado, ct) : null;
        return os ?? throw new NaoEncontradoException(NaoEncontrada);
    }

    private async Task<OrdemServico> CarregarDoClienteAsync(string? codigo, string? documento, CancellationToken ct)
    {
        // Validado antes de procurar a OS, para o erro de formato não depender do código.
        var informado = Documento.Criar(documento);
        var os = await CarregarAsync(codigo, ct);
        var cliente = await clientes.ObterAsync(os.ClienteId, ct);
        return cliente?.Documento == informado ? os : throw new NaoEncontradoException(NaoEncontrada);
    }

    private async Task<AcompanhamentoDto> MontarAsync(OrdemServico os, CancellationToken ct)
    {
        var veiculo = await veiculos.ObterAsync(os.VeiculoId, ct);
        var orcamento = os.OrcamentoAtual;

        return new AcompanhamentoDto(
            os.Status.Descricao(),
            veiculo!.Placa.Valor,
            orcamento is null
                ? null
                : new OrcamentoPublicoDto(
                    orcamento.Numero,
                    orcamento.Situacao.ToString(),
                    orcamento.Total.Valor,
                    [.. orcamento.Linhas.Select(l => new LinhaPublicaDto(
                        l.Descricao, l.Quantidade, l.PrecoUnitario.Valor, l.Subtotal.Valor))]),
            [.. os.Historico.Select(h => new HistoricoPublicoDto(h.Status.Descricao(), h.OcorridoEm))]);
    }

    [GeneratedRegex(@"^[0-9a-f]{32}\z")]
    private static partial Regex FormatoCodigo();
}
