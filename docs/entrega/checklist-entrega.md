# Checklist da entrega

✅ pronto, com evidência no repositório · ⏳ depende de ação antes do envio

## 1. Primeira página do PDF

| Item | Situação |
|---|---|
| Curso: SOAT — Software Architecture; Fase: 1 | ⏳ |
| Número do grupo, nome completo e RM de todos | ⏳ |
| Username no Discord | ⏳ |
| Linguagem e tecnologias: C#, .NET 10, ASP.NET Core, EF Core, PostgreSQL 17, JWT, Swagger, xUnit, Testcontainers, Docker | ⏳ copiar para o PDF |

## 2. Repositório

| Item | Situação | Evidência |
|---|---|---|
| Link clicável no PDF | ⏳ | `https://github.com/leonardo-terra/oficina-mvp` |
| Público durante toda a correção | ⏳ está privado | — |
| `main` protegida e alterações por PR | ⏳ a proteção exige o repositório público; as alterações já entram por PR | Pull requests |
| Branch, tag e hash da entrega | ⏳ | tag `v1.0.0-fase1` |
| Código igual ao do vídeo e da documentação | ⏳ | gravar a partir da tag |
| Sem credenciais, senhas ou tokens | ✅ | `docs/seguranca/evidencias/gitleaks.json` (repetir na versão final) |
| README completo e instruções de execução | ✅ (falta o link do vídeo) | `README.md`, testado em clone limpo |
| Testes com cobertura mínima de 80% | ✅ | `docs/qualidade/cobertura.md`, CI |
| Documentação da API | ✅ | `/swagger`, `docs/api/openapi.json` |
| Relatório de vulnerabilidades | ✅ | `docs/seguranca/relatorio-vulnerabilidades.md` |

## 3. Vídeo

| Item | Situação |
|---|---|
| Gravado conforme `roteiro-video.md`, até 15 minutos, com áudio compreensível e integrantes identificados | ⏳ |
| Publicado no YouTube como público; link no PDF e no README | ⏳ |

## 4. Documentação DDD

| Item | Situação | Evidência |
|---|---|---|
| Event Storming dos três fluxos, com atores, comandos, eventos e políticas | ✅ | `docs/ddd/event-storming.md` |
| Agregados, entidades, objetos de valor e bounded contexts | ✅ | `docs/ddd/diagramas.md` |
| Linguagem ubíqua e glossário | ✅ | `docs/ddd/linguagem-ubiqua.md` |
| Relação com o código | ✅ | `docs/ddd/rastreabilidade.md` |
| Diagramas pedidos nas aulas de DDD | ⏳ conferir com o material da disciplina | — |
| Quadro no Miro com acesso sem pedir permissão | ⏳ link no README, falta liberar a visualização por link e conferir em janela anônima | https://miro.com/app/board/uXjVEIQd2Oo=/ |
| `docs/ddd/event-storming.pdf` e `docs/ddd/diagramas.pdf` exportados | ⏳ | — |

## 5. Funcionalidades

| Funcionalidade | Situação | Teste de integração |
|---|---|---|
| Cliente por CPF/CNPJ; veículo com placa, marca, modelo e ano | ✅ | `CriacaoOrdemServicoTests`, `CadastroTests` |
| Inclusão de serviços, peças e insumos | ✅ | `CriacaoOrdemServicoTests` |
| Orçamento automático, disponibilização, aprovação e rejeição | ✅ | `FluxoCompletoOsTests` |
| Seis status com regras de transição | ✅ | `FluxoCompletoOsTests` |
| Consulta do andamento pelo cliente | ✅ | `AcompanhamentoTests` |
| CRUD de clientes, veículos, serviços, peças e insumos | ✅ | `CadastroTests`, `ServicosTests`, `EstoqueTests` |
| Controle de estoque | ✅ | `EstoqueTests`, `AprovacaoConcorrenteTests` |
| Listagem, detalhe e tempo médio de execução | ✅ | `ConsultasTests` |

## 6. Requisitos técnicos

| Requisito | Situação | Evidência |
|---|---|---|
| Monólito em camadas, APIs REST | ✅ | `docs/arquitetura/arquitetura.md` |
| Banco justificado | ✅ | `docs/arquitetura/decisao-banco-de-dados.md` |
| Swagger/OpenAPI | ✅ | `AutenticacaoTests` |
| JWT nas APIs administrativas | ✅ | `AutenticacaoTests` |
| Validação de CPF/CNPJ e placa | ✅ | `DocumentoTests`, `PlacaTests` |
| Testes unitários, de integração e cobertura | ✅ | `tests/`, `docs/qualidade/cobertura.md` |
| Dockerfile e docker-compose | ✅ | raiz do repositório |
| Execução local documentada | ✅ | `README.md` |
| Transações nos fluxos principais | ✅ | `AprovacaoConcorrenteTests`, `CriacaoOrdemServicoTests` |

## Ordem do fechamento

1. Concluir os itens do DDD (Miro, diagramas da disciplina e exportações) e incluir o link no README.
2. Tornar o repositório público e proteger a `main` (exigir PR e o check `build-test`).
3. Na `main`: CI verde, `scripts/cobertura.ps1` e `scripts/seguranca.ps1` atualizados.
4. Criar a tag `v1.0.0-fase1` e gravar o vídeo a partir dela.
5. Incluir o link do vídeo no README por um último PR, só de documentação.
6. Recriar a tag nesse commit. É o hash dele que vai no PDF; entre ele e o gravado só muda o README.
7. Gerar o PDF único (fora do repositório, em `POS/entrega/`) com os links clicáveis: repositório, branch, tag,
   hash, vídeo, documentação DDD, OpenAPI, cobertura e vulnerabilidades.
8. Abrir todos os links em janela anônima e enviar. Manter tudo público até o fim da revisão de notas.
