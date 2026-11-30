# Cobertura de testes

Gerado por `scripts/cobertura.ps1` sobre o commit `460453d`.

Os **domínios críticos** são `Oficina.Domain` e `Oficina.Application`. O build falha se qualquer um
deles ficar abaixo de 80% de linhas, medidos apenas pelos testes unitários.

## Domínios críticos (testes unitários)

# Summary
<details open><summary>Summary</summary>

|||
|:---|:---|
| Generated on: | 30/11/2026 - 12:08:04 |
| Coverage date: | 30/11/2026 - 12:07:07 |
| Parser: | Cobertura |
| Assemblies: | 2 |
| Classes: | 83 |
| Files: | 34 |
| **Line coverage:** | 95.1% (855 of 899) |
| Covered lines: | 855 |
| Uncovered lines: | 44 |
| Coverable lines: | 899 |
| Total lines: | 1807 |
| **Branch coverage:** | 95.5% (213 of 223) |
| Covered branches: | 213 |
| Total branches: | 223 |
| **Method coverage:** | [Feature is only available for sponsors](https://reportgenerator.io/pro) |

</details>

## Coverage
<details><summary>Oficina.Application - 95%</summary>

|**Name**|**Line**|**Branch**|
|:---|---:|---:|
|**Oficina.Application**|**95%**|**94.1%**|
|Oficina.Application.Atendimento.AberturaOsDto|100%||
|Oficina.Application.Atendimento.AbrirOsRequest|100%||
|Oficina.Application.Atendimento.AcompanhamentoDto|100%||
|Oficina.Application.Atendimento.AcompanhamentoService|100%|85.7%|
|Oficina.Application.Atendimento.AprovacaoRequest|100%||
|Oficina.Application.Atendimento.ClienteResumoDto|0%||
|Oficina.Application.Atendimento.ConsultasOrdemServico|100%|87.5%|
|Oficina.Application.Atendimento.ExecucaoDto|100%||
|Oficina.Application.Atendimento.HistoricoDto|0%||
|Oficina.Application.Atendimento.HistoricoPublicoDto|100%||
|Oficina.Application.Atendimento.ItemSolicitadoDto|100%||
|Oficina.Application.Atendimento.LinhaDto|100%||
|Oficina.Application.Atendimento.LinhaOrcamentoDto|100%||
|Oficina.Application.Atendimento.LinhaPublicaDto|100%||
|Oficina.Application.Atendimento.NotificarOrcamentoGerado|100%||
|Oficina.Application.Atendimento.OrcamentoDetalheDto|0%||
|Oficina.Application.Atendimento.OrcamentoDto|100%||
|Oficina.Application.Atendimento.OrcamentoPublicoDto|100%||
|Oficina.Application.Atendimento.OrdemServicoDetalheDto|0%||
|Oficina.Application.Atendimento.OrdemServicoResumoDto|0%||
|Oficina.Application.Atendimento.OrdemServicoService|100%|94.4%|
|Oficina.Application.Atendimento.OsItensDto|100%||
|Oficina.Application.Atendimento.RejeicaoRequest|100%||
|Oficina.Application.Atendimento.TempoMedioDto|100%||
|Oficina.Application.Atendimento.VeiculoOsDto|100%||
|Oficina.Application.Auth.AuthService|100%|100%|
|Oficina.Application.Auth.TokenGerado|100%||
|Oficina.Application.Cadastro.AtualizarClienteRequest|100%||
|Oficina.Application.Cadastro.AtualizarVeiculoRequest|100%||
|Oficina.Application.Cadastro.ClienteDto|100%||
|Oficina.Application.Cadastro.ClienteRequest|100%||
|Oficina.Application.Cadastro.ClienteService|100%|100%|
|Oficina.Application.Cadastro.ConsultaClienteRequest|0%||
|Oficina.Application.Cadastro.VeiculoDto|100%||
|Oficina.Application.Cadastro.VeiculoRequest|100%||
|Oficina.Application.Cadastro.VeiculoService|100%|100%|
|Oficina.Application.Catalogo.ServicoCatalogoService|100%|87.5%|
|Oficina.Application.Catalogo.ServicoDto|100%||
|Oficina.Application.Catalogo.ServicoRequest|100%||
|Oficina.Application.Comum.ConflitoException|100%||
|Oficina.Application.Comum.NaoEncontradoException|100%||
|Oficina.Application.Comum.Pagina`1|100%||
|Oficina.Application.Comum.Paginacao|100%|100%|
|Oficina.Application.Estoque.AjusteRequest|100%||
|Oficina.Application.Estoque.AtualizarItemRequest|100%||
|Oficina.Application.Estoque.EntradaRequest|100%||
|Oficina.Application.Estoque.EstoqueService|100%|100%|
|Oficina.Application.Estoque.ItemEstoqueDto|100%||
|Oficina.Application.Estoque.ItemEstoqueRequest|100%||
|Oficina.Application.Estoque.MovimentacaoDto|100%||

</details>
<details><summary>Oficina.Domain - 95.1%</summary>

|**Name**|**Line**|**Branch**|
|:---|---:|---:|
|**Oficina.Domain**|**95.1%**|**97%**|
|Oficina.Domain.Atendimento.DiagnosticoIniciado|100%||
|Oficina.Domain.Atendimento.HistoricoStatus|78.5%||
|Oficina.Domain.Atendimento.LinhaOrcamento|85%||
|Oficina.Domain.Atendimento.LinhaPeca|82.3%||
|Oficina.Domain.Atendimento.LinhaServico|82.3%||
|Oficina.Domain.Atendimento.Orcamento|100%|100%|
|Oficina.Domain.Atendimento.OrcamentoAprovado|100%||
|Oficina.Domain.Atendimento.OrcamentoGerado|100%||
|Oficina.Domain.Atendimento.OrcamentoRejeitado|100%||
|Oficina.Domain.Atendimento.OrdemServico|100%|100%|
|Oficina.Domain.Atendimento.OrdemServicoAberta|100%||
|Oficina.Domain.Atendimento.OrdemServicoEncerradaSemExecucao|100%||
|Oficina.Domain.Atendimento.OrdemServicoFinalizada|100%||
|Oficina.Domain.Atendimento.StatusOrdemServicoExtensoes|90%|85.7%|
|Oficina.Domain.Atendimento.VeiculoEntregue|100%||
|Oficina.Domain.Cadastro.Cliente|100%||
|Oficina.Domain.Cadastro.Documento|100%|93.7%|
|Oficina.Domain.Cadastro.Email|88.8%|100%|
|Oficina.Domain.Cadastro.Placa|88.8%|100%|
|Oficina.Domain.Cadastro.Veiculo|100%|100%|
|Oficina.Domain.Catalogo.ServicoCatalogo|100%||
|Oficina.Domain.Comum.AgregadoRaiz|100%||
|Oficina.Domain.Comum.DadoInvalidoException|100%||
|Oficina.Domain.Comum.Dinheiro|100%|100%|
|Oficina.Domain.Comum.Entidade|100%||
|Oficina.Domain.Comum.RegraDeNegocioException|100%||
|Oficina.Domain.Comum.Texto|90.9%|90%|
|Oficina.Domain.Comum.Usuario|63.6%||
|Oficina.Domain.Estoque.EstoqueAjustado|100%||
|Oficina.Domain.Estoque.EstoqueBaixado|100%||
|Oficina.Domain.Estoque.EstoqueEntradaRegistrada|100%||
|Oficina.Domain.Estoque.ItemEstoque|100%|100%|
|Oficina.Domain.Estoque.MovimentacaoEstoque|86.3%||

</details>


## Solução inteira (unitários e integração)

# Summary
<details open><summary>Summary</summary>

|||
|:---|:---|
| Generated on: | 30/11/2026 - 12:08:06 |
| Coverage date: | 30/11/2026 - 12:07:07 - 30/11/2026 - 12:08:01 |
| Parser: | MultiReport (2x Cobertura) |
| Assemblies: | 4 |
| Classes: | 129 |
| Files: | 64 |
| **Line coverage:** | 99.1% (1436 of 1449) |
| Covered lines: | 1436 |
| Uncovered lines: | 13 |
| Coverable lines: | 1449 |
| Total lines: | 3086 |
| **Branch coverage:** | 93.9% (294 of 313) |
| Covered branches: | 294 |
| Total branches: | 313 |
| **Method coverage:** | [Feature is only available for sponsors](https://reportgenerator.io/pro) |

</details>

## Coverage
<details><summary>Oficina.Api - 98%</summary>

|**Name**|**Line**|**Branch**|
|:---|---:|---:|
|**Oficina.Api**|**98%**|**84%**|
|Oficina.Api.Controllers.AcompanhamentoController|100%||
|Oficina.Api.Controllers.AuthController|100%|100%|
|Oficina.Api.Controllers.ClientesController|100%||
|Oficina.Api.Controllers.ConsultasOrdemServicoController|100%||
|Oficina.Api.Controllers.ItensEstoqueController|100%||
|Oficina.Api.Controllers.LoginRequest|100%||
|Oficina.Api.Controllers.MetricasController|100%||
|Oficina.Api.Controllers.OrdensServicoController|100%||
|Oficina.Api.Controllers.ServicosController|100%||
|Oficina.Api.Controllers.VeiculosController|100%||
|Oficina.Api.Erros.TratadorDeExcecoes|87%|76.4%|
|Oficina.Api.FiltroSegurancaSwagger|100%|100%|
|Program|100%|100%|

</details>
<details><summary>Oficina.Application - 99.5%</summary>

|**Name**|**Line**|**Branch**|
|:---|---:|---:|
|**Oficina.Application**|**99.5%**|**98.3%**|
|Oficina.Application.Atendimento.AberturaOsDto|100%||
|Oficina.Application.Atendimento.AbrirOsRequest|100%||
|Oficina.Application.Atendimento.AcompanhamentoDto|100%||
|Oficina.Application.Atendimento.AcompanhamentoService|100%|92.8%|
|Oficina.Application.Atendimento.AprovacaoRequest|100%||
|Oficina.Application.Atendimento.ClienteResumoDto|100%||
|Oficina.Application.Atendimento.ConsultasOrdemServico|100%|100%|
|Oficina.Application.Atendimento.ExecucaoDto|100%||
|Oficina.Application.Atendimento.HistoricoDto|100%||
|Oficina.Application.Atendimento.HistoricoPublicoDto|100%||
|Oficina.Application.Atendimento.ItemSolicitadoDto|100%||
|Oficina.Application.Atendimento.LinhaDto|100%||
|Oficina.Application.Atendimento.LinhaOrcamentoDto|100%||
|Oficina.Application.Atendimento.LinhaPublicaDto|100%||
|Oficina.Application.Atendimento.NotificarOrcamentoGerado|100%||
|Oficina.Application.Atendimento.OrcamentoDetalheDto|0%||
|Oficina.Application.Atendimento.OrcamentoDto|100%||
|Oficina.Application.Atendimento.OrcamentoPublicoDto|100%||
|Oficina.Application.Atendimento.OrdemServicoDetalheDto|100%||
|Oficina.Application.Atendimento.OrdemServicoResumoDto|100%||
|Oficina.Application.Atendimento.OrdemServicoService|100%|100%|
|Oficina.Application.Atendimento.OsItensDto|100%||
|Oficina.Application.Atendimento.RejeicaoRequest|100%||
|Oficina.Application.Atendimento.TempoMedioDto|100%||
|Oficina.Application.Atendimento.VeiculoOsDto|100%||
|Oficina.Application.Auth.AuthService|100%|100%|
|Oficina.Application.Auth.TokenGerado|100%||
|Oficina.Application.Cadastro.AtualizarClienteRequest|100%||
|Oficina.Application.Cadastro.AtualizarVeiculoRequest|100%||
|Oficina.Application.Cadastro.ClienteDto|100%||
|Oficina.Application.Cadastro.ClienteRequest|100%||
|Oficina.Application.Cadastro.ClienteService|100%|100%|
|Oficina.Application.Cadastro.ConsultaClienteRequest|100%||
|Oficina.Application.Cadastro.VeiculoDto|100%||
|Oficina.Application.Cadastro.VeiculoRequest|100%||
|Oficina.Application.Cadastro.VeiculoService|100%|100%|
|Oficina.Application.Catalogo.ServicoCatalogoService|100%|87.5%|
|Oficina.Application.Catalogo.ServicoDto|100%||
|Oficina.Application.Catalogo.ServicoRequest|100%||
|Oficina.Application.Comum.ConflitoException|100%||
|Oficina.Application.Comum.NaoEncontradoException|100%||
|Oficina.Application.Comum.Pagina`1|100%||
|Oficina.Application.Comum.Paginacao|100%|100%|
|Oficina.Application.Estoque.AjusteRequest|100%||
|Oficina.Application.Estoque.AtualizarItemRequest|100%||
|Oficina.Application.Estoque.EntradaRequest|100%||
|Oficina.Application.Estoque.EstoqueService|100%|100%|
|Oficina.Application.Estoque.ItemEstoqueDto|100%||
|Oficina.Application.Estoque.ItemEstoqueRequest|100%||
|Oficina.Application.Estoque.MovimentacaoDto|100%||

</details>
<details><summary>Oficina.Domain - 98.9%</summary>

|**Name**|**Line**|**Branch**|
|:---|---:|---:|
|**Oficina.Domain**|**98.9%**|**98%**|
|Oficina.Domain.Atendimento.DiagnosticoIniciado|100%||
|Oficina.Domain.Atendimento.HistoricoStatus|100%||
|Oficina.Domain.Atendimento.LinhaOrcamento|100%||
|Oficina.Domain.Atendimento.LinhaPeca|100%||
|Oficina.Domain.Atendimento.LinhaServico|100%||
|Oficina.Domain.Atendimento.Orcamento|100%|100%|
|Oficina.Domain.Atendimento.OrcamentoAprovado|100%||
|Oficina.Domain.Atendimento.OrcamentoGerado|100%||
|Oficina.Domain.Atendimento.OrcamentoRejeitado|100%||
|Oficina.Domain.Atendimento.OrdemServico|100%|100%|
|Oficina.Domain.Atendimento.OrdemServicoAberta|100%||
|Oficina.Domain.Atendimento.OrdemServicoEncerradaSemExecucao|100%||
|Oficina.Domain.Atendimento.OrdemServicoFinalizada|100%||
|Oficina.Domain.Atendimento.StatusOrdemServicoExtensoes|90%|85.7%|
|Oficina.Domain.Atendimento.VeiculoEntregue|100%||
|Oficina.Domain.Cadastro.Cliente|100%||
|Oficina.Domain.Cadastro.Documento|100%|100%|
|Oficina.Domain.Cadastro.Email|88.8%|100%|
|Oficina.Domain.Cadastro.Placa|88.8%|100%|
|Oficina.Domain.Cadastro.Veiculo|100%|100%|
|Oficina.Domain.Catalogo.ServicoCatalogo|100%||
|Oficina.Domain.Comum.AgregadoRaiz|100%||
|Oficina.Domain.Comum.DadoInvalidoException|100%||
|Oficina.Domain.Comum.Dinheiro|100%|100%|
|Oficina.Domain.Comum.Entidade|100%||
|Oficina.Domain.Comum.RegraDeNegocioException|100%||
|Oficina.Domain.Comum.Texto|90.9%|90%|
|Oficina.Domain.Comum.Usuario|90.9%||
|Oficina.Domain.Estoque.EstoqueAjustado|100%||
|Oficina.Domain.Estoque.EstoqueBaixado|100%||
|Oficina.Domain.Estoque.EstoqueEntradaRegistrada|100%||
|Oficina.Domain.Estoque.ItemEstoque|100%|100%|
|Oficina.Domain.Estoque.MovimentacaoEstoque|100%||

</details>
<details><summary>Oficina.Infrastructure - 99.4%</summary>

|**Name**|**Line**|**Branch**|
|:---|---:|---:|
|**Oficina.Infrastructure**|**99.4%**|**82.5%**|
|Oficina.Infrastructure.DependencyInjection|100%||
|Oficina.Infrastructure.Notificacoes.NotificadorLog|100%||
|Oficina.Infrastructure.Persistencia.Configuracoes.ClienteConfiguration|100%||
|Oficina.Infrastructure.Persistencia.Configuracoes.ConversorDinheiro|100%||
|Oficina.Infrastructure.Persistencia.Configuracoes.HistoricoStatusConfigurat<br/>ion|100%||
|Oficina.Infrastructure.Persistencia.Configuracoes.ItemEstoqueConfiguration|100%||
|Oficina.Infrastructure.Persistencia.Configuracoes.LinhaOrcamentoConfigurati<br/>on|100%||
|Oficina.Infrastructure.Persistencia.Configuracoes.LinhaPecaConfiguration|100%||
|Oficina.Infrastructure.Persistencia.Configuracoes.LinhaServicoConfiguration|100%||
|Oficina.Infrastructure.Persistencia.Configuracoes.MovimentacaoEstoqueConfig<br/>uration|100%||
|Oficina.Infrastructure.Persistencia.Configuracoes.OrcamentoConfiguration|100%||
|Oficina.Infrastructure.Persistencia.Configuracoes.OrdemServicoConfiguration|100%|100%|
|Oficina.Infrastructure.Persistencia.Configuracoes.ServicoCatalogoConfigurat<br/>ion|100%||
|Oficina.Infrastructure.Persistencia.Configuracoes.UsuarioConfiguration|100%||
|Oficina.Infrastructure.Persistencia.Configuracoes.VeiculoConfiguration|100%||
|Oficina.Infrastructure.Persistencia.DespachanteEventos|100%|100%|
|Oficina.Infrastructure.Persistencia.FabricaDeDesign|0%||
|Oficina.Infrastructure.Persistencia.OficinaDbContext|100%|100%|
|Oficina.Infrastructure.Persistencia.Repositorios.ClienteRepository|100%||
|Oficina.Infrastructure.Persistencia.Repositorios.ConsultaOrdemServico|100%|100%|
|Oficina.Infrastructure.Persistencia.Repositorios.ItemEstoqueRepository|100%||
|Oficina.Infrastructure.Persistencia.Repositorios.OrdemServicoRepository|100%||
|Oficina.Infrastructure.Persistencia.Repositorios.Repositorio`1|100%||
|Oficina.Infrastructure.Persistencia.Repositorios.ServicoCatalogoRepository|100%||
|Oficina.Infrastructure.Persistencia.Repositorios.UsuarioRepository|100%||
|Oficina.Infrastructure.Persistencia.Repositorios.VeiculoRepository|100%||
|Oficina.Infrastructure.Persistencia.SeedAdministrador|88.8%|75%|
|Oficina.Infrastructure.Persistencia.UnitOfWork|100%||
|Oficina.Infrastructure.Seguranca.ConfiguracaoObrigatoria|100%|100%|
|Oficina.Infrastructure.Seguranca.GeradorTokenJwt|100%||
|Oficina.Infrastructure.Seguranca.OpcoesAdmin|100%|100%|
|Oficina.Infrastructure.Seguranca.OpcoesJwt|100%|57.1%|
|Oficina.Infrastructure.Seguranca.VerificadorSenha|100%|100%|

</details>

