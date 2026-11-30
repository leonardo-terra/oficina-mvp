# Linguagem Ubíqua

Os nomes da coluna "No código" são usados sem acentos em classes, métodos e tabelas.

## Glossário

| Termo | Definição | Contexto | No código |
|---|---|---|---|
| Cliente | Pessoa física ou jurídica dona de um ou mais veículos, identificada por CPF ou CNPJ | Cadastro | `Cliente` |
| Documento | CPF ou CNPJ válido (o CNPJ pode ser alfanumérico) | Cadastro | `Documento` |
| Veículo | Automóvel de um cliente, identificado pela placa, com marca, modelo e ano | Cadastro | `Veiculo` |
| Placa | Identificação do veículo no padrão antigo (ABC1234) ou Mercosul (ABC1D23) | Cadastro | `Placa` |
| Serviço | Trabalho oferecido pela oficina, com preço de tabela (ex.: troca de óleo) | Catálogo | `ServicoCatalogo` |
| Peça | Componente instalado no veículo, com preço e saldo em estoque | Estoque | `ItemEstoque` (`TipoItem.Peca`) |
| Insumo | Material consumido no serviço, com preço e saldo em estoque | Estoque | `ItemEstoque` (`TipoItem.Insumo`) |
| Saldo | Quantidade disponível de um item; nunca fica negativo | Estoque | `ItemEstoque.Saldo` |
| Movimentação | Registro de entrada, saída ou ajuste do saldo | Estoque | `MovimentacaoEstoque` |
| Ordem de Serviço (OS) | Registro do atendimento de um veículo, do recebimento à entrega | Atendimento | `OrdemServico` |
| Diagnóstico | Etapa em que a oficina avalia o veículo e define serviços, peças e insumos | Atendimento | `IniciarDiagnostico` |
| Orçamento | Fotografia dos itens enviada ao cliente, com os preços fixados na inclusão de cada item; não muda depois de gerada | Atendimento | `Orcamento` |
| Aprovação | Aceite do orçamento pelo cliente; inicia a execução e baixa o estoque | Atendimento | `AprovarOrcamento` |
| Rejeição | Recusa do orçamento; a OS volta para diagnóstico | Atendimento | `RejeitarOrcamento` |
| Execução | Período entre a aprovação e a finalização | Atendimento | `InicioExecucaoEm`, `FinalizadaEm` |
| Encerramento sem execução | Fim da OS quando o cliente desiste depois de rejeitar o orçamento | Atendimento | `EncerrarSemExecucao` |
| Entrega | Devolução do veículo ao cliente; encerra a OS | Atendimento | `RegistrarEntrega` |
| Código de acompanhamento | Segredo aleatório que permite ao cliente consultar e decidir sobre a própria OS | Atendimento | `CodigoAcompanhamento` |
| Tempo médio de execução | Média de `FinalizadaEm − InicioExecucaoEm` das OS que foram executadas | Atendimento | consulta de métricas |
| Administrador | Funcionário da oficina autenticado nas APIs administrativas | Autenticação | `Usuario` |

## Status da Ordem de Serviço

| Termo | No código | Significado |
|---|---|---|
| Recebida | `Recebida` | OS aberta, veículo na oficina |
| Em diagnóstico | `EmDiagnostico` | Avaliação em andamento ou orçamento em revisão |
| Aguardando aprovação | `AguardandoAprovacao` | Orçamento disponível para o cliente |
| Em execução | `EmExecucao` | Orçamento aprovado, serviço em andamento |
| Finalizada | `Finalizada` | Serviço concluído ou encerrado sem execução |
| Entregue | `Entregue` | Veículo devolvido ao cliente |
