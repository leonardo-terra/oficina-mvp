# Arquitetura

## Visão geral

Um único processo (monólito), em quatro camadas. As dependências apontam para o domínio.

| Camada | Responsabilidade | Depende de |
|---|---|---|
| `Oficina.Domain` | Agregados, objetos de valor, eventos e invariantes. Sem frameworks | — |
| `Oficina.Application` | Casos de uso, DTOs e portas (repositórios, `IUnitOfWork`, `INotificadorCliente`) | Domain |
| `Oficina.Infrastructure` | Implementação das portas: EF Core, PostgreSQL, JWT, senha e notificação | Application |
| `Oficina.Api` | Controllers, autenticação, limite de requisições, erros e Swagger | Application, Infrastructure |

Por que monólito em camadas: é um MVP com uma equipe pequena, um banco e um fluxo transacional entre OS e
estoque. Separar em serviços traria transações distribuídas sem benefício agora. As pastas por contexto deixam
as fronteiras visíveis caso uma extração faça sentido no futuro.

## Caminho de uma requisição

```mermaid
sequenceDiagram
    participant C as Cliente
    participant A as AcompanhamentoController
    participant S as AcompanhamentoService
    participant O as OrdemServico
    participant E as ItemEstoque
    participant U as UnitOfWork
    participant B as PostgreSQL
    C->>A: POST aprovação (código, documento)
    A->>S: AprovarAsync
    S->>B: carrega OS e cliente
    S->>O: AprovarOrcamento
    S->>B: carrega itens
    S->>E: Baixar (cada peça)
    S->>U: SalvarAsync
    U->>B: uma transação (OS, histórico, saldos, movimentações)
    B-->>U: commit ou conflito
    U-->>U: despacha eventos de domínio
    A-->>C: 200 ou 409
```

## Decisões

| Decisão | Motivo | Consequência |
|---|---|---|
| Regras dentro dos agregados | Transições e saldo não podem ser contornados por um caso de uso | Domínio testável sem banco |
| Um `SaveChanges` por caso de uso | Cada operação é atômica | A aprovação grava OS e estoque juntos, ou nada |
| Concorrência otimista (`xmin`) em `OrdemServico` e `ItemEstoque` | Evita sobrescrita sem travar linhas | Quem perde recebe 409 e repete |
| `Revisao` na raiz da OS | Mudar só um filho também precisa invalidar leituras antigas | A raiz é atualizada em toda alteração |
| Eventos despachados após o commit | Falha na notificação não pode desfazer o orçamento | Não há garantia de reentrega; um *outbox* seria o próximo passo |
| Baixa de estoque dentro do caso de uso, não em um handler | Precisa estar na mesma transação da aprovação | O contexto de Atendimento coordena o de Estoque |
| Leituras por uma porta própria (`IConsultaOrdemServico`) | Listagem e métricas não precisam carregar agregados para alteração | Projeções ficam na infraestrutura |
| Serviços de aplicação simples, sem mediador | Menos indireção para o tamanho do MVP | Controllers chamam o caso de uso diretamente |
| Autorização negada por padrão | Uma rota nova nasce protegida | Rotas públicas precisam declarar `AllowAnonymous` |
