# Diagramas de domínio

## Mapa de contextos

| Bounded Context | Tipo de subdomínio | Responsabilidade |
|---|---|---|
| Atendimento | Principal (core) | Ordem de serviço, orçamento, status e acompanhamento |
| Cadastro | Suporte | Clientes e veículos |
| Catálogo | Suporte | Serviços e preços |
| Estoque | Suporte | Peças, insumos, saldo e movimentações |
| Autenticação | Genérico | Acesso do administrador |

No monólito, cada contexto é uma pasta em cada camada. Atendimento é o consumidor (downstream) dos demais:
referencia agregados externos por `Id` e copia descrição e preço para as próprias linhas.

```mermaid
flowchart TB
    AUT[Autenticação · genérico]
    CAD[Cadastro · suporte]
    CAT[Catálogo · suporte]
    EST[Estoque · suporte]
    ATD[Atendimento · core]
    CAD -- "U → D: ClienteId, VeiculoId" --> ATD
    CAT -- "U → D: preço e descrição copiados" --> ATD
    EST -- "U → D: preço copiado" --> ATD
    ATD -- "baixa de estoque na aprovação" --> EST
    AUT -. "protege as APIs administrativas" .-> ATD
```

## Agregados, entidades e objetos de valor

| Agregado (raiz) | Entidades internas | Objetos de valor |
|---|---|---|
| `Cliente` | — | `Documento`, `Email` |
| `Veiculo` | — | `Placa` |
| `ServicoCatalogo` | — | `Dinheiro` |
| `ItemEstoque` | `MovimentacaoEstoque` | `Dinheiro` |
| `OrdemServico` | `LinhaServico`, `LinhaPeca`, `Orcamento`, `LinhaOrcamento`, `HistoricoStatus` | `Dinheiro` |

```mermaid
classDiagram
    class Cliente {
        +Nome
        +Documento Documento
        +Email Email
        +Telefone
    }
    class Veiculo {
        +ClienteId
        +Placa Placa
        +Marca
        +Modelo
        +Ano
    }
    class ServicoCatalogo {
        +Nome
        +Descricao
        +Dinheiro Preco
    }
    class ItemEstoque {
        +Codigo
        +Nome
        +TipoItem Tipo
        +Dinheiro Preco
        +Saldo
        +RegistrarEntrada()
        +Baixar()
        +Ajustar()
    }
    class MovimentacaoEstoque {
        +Tipo
        +Quantidade
        +SaldoResultante
    }
    class OrdemServico {
        +Status
        +CodigoAcompanhamento
        +Abrir()
        +IniciarDiagnostico()
        +GerarOrcamento()
        +AprovarOrcamento()
        +RejeitarOrcamento()
        +EncerrarSemExecucao()
        +Finalizar()
        +RegistrarEntrega()
    }
    class Orcamento {
        +Numero
        +Total
        +Situacao
    }
    Cliente "1" <.. "0..*" Veiculo : ClienteId
    Cliente "1" <.. "0..*" OrdemServico : ClienteId
    Veiculo "1" <.. "0..*" OrdemServico : VeiculoId
    ServicoCatalogo "1" <.. "0..*" OrdemServico : LinhaServico
    ItemEstoque "1" <.. "0..*" OrdemServico : LinhaPeca
    ItemEstoque "1" *-- "0..*" MovimentacaoEstoque
    OrdemServico "1" *-- "0..*" LinhaServico
    OrdemServico "1" *-- "0..*" LinhaPeca
    OrdemServico "1" *-- "0..*" HistoricoStatus
    OrdemServico "1" *-- "0..*" Orcamento
    Orcamento "1" *-- "1..*" LinhaOrcamento
```

## Estados da Ordem de Serviço

```mermaid
stateDiagram-v2
    [*] --> Recebida: Abrir
    Recebida --> EmDiagnostico: IniciarDiagnostico
    EmDiagnostico --> AguardandoAprovacao: GerarOrcamento
    AguardandoAprovacao --> EmExecucao: AprovarOrcamento
    AguardandoAprovacao --> EmDiagnostico: RejeitarOrcamento
    EmDiagnostico --> Finalizada: EncerrarSemExecucao (último orçamento rejeitado)
    EmExecucao --> Finalizada: Finalizar
    Finalizada --> Entregue: RegistrarEntrega
    Entregue --> [*]
```

> Pendente: conferir os diagramas pedidos nas aulas da disciplina de DDD e acrescentar os que faltarem.
