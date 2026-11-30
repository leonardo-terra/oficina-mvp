# Event Storming

Escrito antes do código e revisado sobre a versão implementada. É a base do quadro no Miro. A ligação de cada
comando, evento e política com o código está em [rastreabilidade.md](rastreabilidade.md).

**Legenda:** 👤 Ator · 🟦 Comando · 🟨 Agregado · 🟧 Evento de domínio · 🟪 Política ou regra · 🟩 Modelo de leitura · 🌐 Sistema externo

## Fluxo 1 — Criação da Ordem de Serviço

| # | 👤 Ator | 🟦 Comando | 🟨 Agregado | 🟧 Evento | 🟪 Política / regra | Próximo passo |
|---|---|---|---|---|---|---|
| 1 | Administrador | Abrir OS (documento, veículo, itens) | OrdemServico, Veiculo | `OrdemServicoAberta` | O cliente precisa existir. Placa nova cria o veículo na mesma transação; placa existente tem de ser do cliente. Nasce **Recebida** com código de acompanhamento | Iniciar diagnóstico |
| 2 | Administrador | Iniciar diagnóstico | OrdemServico | `DiagnosticoIniciado` | Só a partir de Recebida | Ajustar itens |
| 3 | Administrador | Incluir ou remover serviço, peça ou insumo | OrdemServico | — | Só em Recebida ou Em diagnóstico. O preço é copiado na inclusão. Item repetido soma quantidade (1 a 1000) e mantém o preço da primeira inclusão | Concluir diagnóstico |
| 4 | Administrador | Concluir diagnóstico (gerar orçamento) | OrdemServico | `OrcamentoGerado` | Exige ao menos um item. Total automático sobre os preços fixados na inclusão de cada item. Passa a **Aguardando aprovação** | Política 5 |
| 5 | Sistema | Disponibilizar orçamento | — | — | Quando `OrcamentoGerado`, notificar o cliente (🌐 notificador, `NotificarOrcamentoGerado`; no MVP, registro em log). Falha na notificação não desfaz o orçamento. O orçamento fica na API de acompanhamento | Cliente decide |

```mermaid
flowchart LR
    A([Administrador]) --> C1[Abrir OS] --> E1{{OrdemServicoAberta}}
    E1 --> C2[Iniciar diagnóstico] --> E2{{DiagnosticoIniciado}}
    E2 --> C3[Incluir itens] --> C4[Gerar orçamento] --> E3{{OrcamentoGerado}}
    E3 --> P1[/Política: notificar cliente/] --> L1[(Acompanhamento da OS)]
```

## Fluxo 2 — Acompanhamento da Ordem de Serviço

| # | 👤 Ator | 🟦 Comando | 🟨 Agregado | 🟧 Evento | 🟪 Política / regra | Próximo passo |
|---|---|---|---|---|---|---|
| 1 | Cliente | Consultar andamento | — | — | 🟩 Status, placa, orçamento e histórico, pelo código de acompanhamento. Sem dados pessoais | Aprovar ou rejeitar |
| 2 | Cliente | Aprovar orçamento | OrdemServico | `OrcamentoAprovado` | Exige código e CPF/CNPJ. Passa a **Em execução** | Política 3 |
| 3 | Sistema | Baixar estoque | ItemEstoque | `EstoqueBaixado` | Na mesma transação da aprovação. Sem saldo, nada é gravado | Finalizar |
| 4 | Cliente | Rejeitar orçamento (motivo opcional) | OrdemServico | `OrcamentoRejeitado` | Volta para **Em diagnóstico** | Revisar ou encerrar |
| 5 | Administrador | Encerrar sem execução | OrdemServico | `OrdemServicoEncerradaSemExecucao` | Só se o último orçamento foi rejeitado. Passa a **Finalizada** | Registrar entrega |
| 6 | Administrador | Finalizar serviço | OrdemServico | `OrdemServicoFinalizada` | Só a partir de Em execução. Passa a **Finalizada** | Registrar entrega |
| 7 | Administrador | Registrar entrega | OrdemServico | `VeiculoEntregue` | Só a partir de Finalizada. Passa a **Entregue** | Fim |
| 8 | Administrador | Consultar OS e tempo médio | — | — | 🟩 Listagem, detalhe e média de execução (só OS executadas) | — |

```mermaid
flowchart LR
    CL([Cliente]) --> Q[Consultar andamento]
    CL --> AP[Aprovar] --> E1{{OrcamentoAprovado}} --> P1[/Mesma transação: baixar estoque/] --> E2{{EstoqueBaixado}}
    CL --> RJ[Rejeitar] --> E3{{OrcamentoRejeitado}} --> D[Em diagnóstico]
    D --> EN[Encerrar sem execução] --> E4{{OrdemServicoEncerradaSemExecucao}}
    E2 --> FI[Finalizar] --> E5{{OrdemServicoFinalizada}}
    E4 --> ET[Registrar entrega]
    E5 --> ET --> E6{{VeiculoEntregue}}
```

## Fluxo 3 — Gestão de peças e insumos

| # | 👤 Ator | 🟦 Comando | 🟨 Agregado | 🟧 Evento | 🟪 Política / regra | Próximo passo |
|---|---|---|---|---|---|---|
| 1 | Administrador | Cadastrar, alterar ou excluir item | ItemEstoque | — | Código único. Alterar o cadastro não muda o saldo. Não exclui item com saída ou usado em OS | Registrar entrada |
| 2 | Administrador | Registrar entrada | ItemEstoque | `EstoqueEntradaRegistrada` | Quantidade positiva; gera movimentação | — |
| 3 | Administrador | Ajustar saldo | ItemEstoque | `EstoqueAjustado` | Novo saldo não negativo e motivo obrigatório | — |
| 4 | Sistema | Baixar estoque | ItemEstoque | `EstoqueBaixado` | Disparado pela aprovação do orçamento. Saldo nunca fica negativo; alterações simultâneas geram conflito | — |
| 5 | Administrador | Consultar movimentações | — | — | 🟩 Histórico com saldo resultante | — |

```mermaid
flowchart LR
    A([Administrador]) --> C1[Cadastrar item]
    A --> C2[Registrar entrada] --> E1{{EstoqueEntradaRegistrada}}
    A --> C3[Ajustar saldo] --> E2{{EstoqueAjustado}}
    AP{{OrcamentoAprovado}} --> P[/Baixar estoque/] --> E3{{EstoqueBaixado}}
    E1 & E2 & E3 --> L[(Saldo e movimentações)]
```

## Pontos de dúvida e decisões

| Dúvida | Decisão |
|---|---|
| O que acontece quando o orçamento é rejeitado? | Não há sétimo status. A OS volta para Em diagnóstico; se o cliente desistir, é encerrada sem execução |
| Quando o estoque é baixado? | Na aprovação, na mesma transação. Sem saldo, a aprovação falha inteira |
| Quando o orçamento é gerado? | Ao concluir o diagnóstico |
| Quando o preço é fixado? | Quando o item é incluído na OS. Remover e incluir de novo aplica o preço atual |
| Quando os itens podem mudar? | Em Recebida ou Em diagnóstico |
| Como o cliente se identifica? | Código aleatório de 128 bits para consultar; código e CPF/CNPJ para decidir |
| Como medir o tempo médio? | Da aprovação à finalização, só em OS executadas; é medido por OS, não por serviço |
| Como funciona a exclusão? | Física quando não há vínculo; com vínculo, é recusada |
| Reparos adicionais durante a execução? | Fora do MVP |
| E duas operações simultâneas? | Concorrência otimista: quem leu dados desatualizados recebe conflito e repete |
