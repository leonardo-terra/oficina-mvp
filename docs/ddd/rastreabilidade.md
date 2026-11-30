# Rastreabilidade: documentação DDD e código

## Agregados e objetos de valor

| Elemento | Tipo | Arquivo | Testes |
|---|---|---|---|
| `Cliente` | Agregado | `src/Oficina.Domain/Cadastro/Cliente.cs` | `ClienteEVeiculoTests` |
| `Veiculo` | Agregado | `src/Oficina.Domain/Cadastro/Veiculo.cs` | `ClienteEVeiculoTests` |
| `ServicoCatalogo` | Agregado | `src/Oficina.Domain/Catalogo/ServicoCatalogo.cs` | `ServicoTests` |
| `ItemEstoque` | Agregado | `src/Oficina.Domain/Estoque/ItemEstoque.cs` | `ItemEstoqueTests` |
| `OrdemServico` | Agregado | `src/Oficina.Domain/Atendimento/OrdemServico.cs` | `OrdemServicoTransicoesTests`, `OrdemServicoOrcamentoTests` |
| `MovimentacaoEstoque` | Entidade | `src/Oficina.Domain/Estoque/MovimentacaoEstoque.cs` | `ItemEstoqueTests` |
| `Orcamento`, `LinhaOrcamento` | Entidades | `src/Oficina.Domain/Atendimento/Orcamento.cs` | `OrdemServicoOrcamentoTests` |
| `LinhaServico`, `LinhaPeca`, `HistoricoStatus` | Entidades | `src/Oficina.Domain/Atendimento/Linhas.cs` | `OrdemServicoOrcamentoTests` |
| `Documento` | Objeto de valor | `src/Oficina.Domain/Cadastro/Documento.cs` | `DocumentoTests` |
| `Placa` | Objeto de valor | `src/Oficina.Domain/Cadastro/Placa.cs` | `PlacaTests` |
| `Email` | Objeto de valor | `src/Oficina.Domain/Cadastro/Email.cs` | `EmailTests` |
| `Dinheiro` | Objeto de valor | `src/Oficina.Domain/Comum/Dinheiro.cs` | `DinheiroTests` |
| `Usuario` | Entidade (autenticação) | `src/Oficina.Domain/Comum/Usuario.cs` | `AutenticacaoTests` |

## Comandos, eventos e rotas

| Comando | Método de domínio | Caso de uso | Evento | Rota |
|---|---|---|---|---|
| Abrir OS | `OrdemServico.Abrir` | `OrdemServicoService.AbrirAsync` | `OrdemServicoAberta` | `POST /api/ordens-servico` |
| Iniciar diagnóstico | `IniciarDiagnostico` | `IniciarDiagnosticoAsync` | `DiagnosticoIniciado` | `POST .../{id}/diagnostico` |
| Incluir itens | `AdicionarServico`, `AdicionarPeca` | `AdicionarServicoAsync`, `AdicionarPecaAsync` | — | `POST .../{id}/servicos`, `.../pecas` |
| Remover itens | `RemoverServico`, `RemoverPeca` | `RemoverServicoAsync`, `RemoverPecaAsync` | — | `DELETE .../{id}/servicos/{servicoId}`, `.../pecas/{itemId}` |
| Gerar orçamento | `GerarOrcamento` | `GerarOrcamentoAsync` | `OrcamentoGerado` | `POST .../{id}/orcamento` |
| Aprovar orçamento | `AprovarOrcamento` | `AcompanhamentoService.AprovarAsync` | `OrcamentoAprovado` | `POST /api/acompanhamento/{codigo}/orcamento/aprovacao` |
| Rejeitar orçamento | `RejeitarOrcamento` | `AcompanhamentoService.RejeitarAsync` | `OrcamentoRejeitado` | `POST .../orcamento/rejeicao` |
| Encerrar sem execução | `EncerrarSemExecucao` | `EncerrarSemExecucaoAsync` | `OrdemServicoEncerradaSemExecucao` | `POST .../{id}/encerramento-sem-execucao` |
| Finalizar | `Finalizar` | `FinalizarAsync` | `OrdemServicoFinalizada` | `POST .../{id}/finalizacao` |
| Registrar entrega | `RegistrarEntrega` | `RegistrarEntregaAsync` | `VeiculoEntregue` | `POST .../{id}/entrega` |
| Registrar entrada | `ItemEstoque.RegistrarEntrada` | `EstoqueService.RegistrarEntradaAsync` | `EstoqueEntradaRegistrada` | `POST /api/itens-estoque/{id}/entradas` |
| Ajustar saldo | `ItemEstoque.Ajustar` | `EstoqueService.AjustarAsync` | `EstoqueAjustado` | `POST /api/itens-estoque/{id}/ajustes` |
| Baixar estoque | `ItemEstoque.Baixar` | `AcompanhamentoService.AprovarAsync` | `EstoqueBaixado` | (parte da aprovação) |

Os eventos do Atendimento estão em `src/Oficina.Domain/Atendimento/Eventos.cs`, e os de Estoque em
`src/Oficina.Domain/Estoque/Eventos.cs`. Eles são despachados pelo `UnitOfWork` depois do commit.

## Políticas e regras

| Política ou regra | Onde está | Teste que a protege |
|---|---|---|
| Quando `OrcamentoGerado`, notificar o cliente | `NotificarOrcamentoGerado`, `INotificadorCliente`, `NotificadorLog` | `Notificador_recebe_a_os_do_orcamento_gerado`, `Falha_no_notificador_nao_desfaz_o_orcamento` |
| Aprovação baixa o estoque na mesma transação | `AcompanhamentoService.AprovarAsync` | `Sem_saldo_a_aprovacao_retorna_409_e_nada_muda`, `Duas_os_aprovadas_ao_mesmo_tempo_nao_se_sobrescrevem` |
| Só transições válidas de status | `OrdemServico` | `Transicao_proibida_falha_sem_alterar_nada` |
| Orçamento não muda com o preço de tabela | `Orcamento.Gerar` | `Preco_alterado_depois_nao_muda_o_orcamento` |
| Item repetido soma, de 1 a 1000 | `OrdemServico.AdicionarPeca` | `Soma_de_linha_repetida_nao_passa_de_mil` |
| Itens só mudam antes do orçamento | `OrdemServico` | `Itens_so_mudam_em_recebida_ou_diagnostico` |
| Encerrar exige orçamento rejeitado | `EncerrarSemExecucao` | `Encerrar_sem_rejeicao_falha` |
| Saldo nunca negativo | `ItemEstoque.Baixar` e `CHECK` no banco | `Baixa_acima_do_saldo_falha_sem_alterar_nada` |
| Placa existente deve ser do cliente | `OrdemServicoService.AbrirAsync` | `Veiculo_de_outro_cliente_gera_conflito` |
| Veículo novo e OS na mesma gravação | `OrdemServicoService.AbrirAsync` | `Falha_em_um_item_nao_grava_o_veiculo_novo` |
| Cliente só decide sobre a própria OS | `AcompanhamentoService` | `Documento_errado_e_codigo_inexistente_retornam_404_igual` |
| Tempo médio só de OS executadas | `ConsultasOrdemServico.TempoMedioAsync` | `Tempo_medio_considera_apenas_os_executadas_do_servico` |

## Status

| Status (enunciado) | Enum `StatusOrdemServico` |
|---|---|
| Recebida | `Recebida` |
| Em diagnóstico | `EmDiagnostico` |
| Aguardando aprovação | `AguardandoAprovacao` |
| Em execução | `EmExecucao` |
| Finalizada | `Finalizada` |
| Entregue | `Entregue` |

## Contextos no código

Cada bounded context é uma pasta `Cadastro`, `Catalogo`, `Estoque` ou `Atendimento` em `Domain` e `Application`.
Em `Infrastructure`, as configurações e os repositórios são arquivos separados por contexto.
