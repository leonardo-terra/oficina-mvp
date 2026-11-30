# Oficina MVP

Back-end do Sistema Integrado de Atendimento e Execução de Serviços de uma oficina mecânica.
Tech Challenge da Fase 1 do curso SOAT (Software Architecture).

## Objetivo

Substituir anotações e planilhas por um sistema que controla ordens de serviço, clientes, veículos, serviços,
peças e insumos, e que permite ao cliente acompanhar o serviço e aprovar o orçamento.

## Descrição da solução

- A oficina abre a ordem de serviço (OS) para um cliente identificado por CPF ou CNPJ e para um veículo.
- Durante o diagnóstico, inclui serviços, peças e insumos. Ao concluí-lo, o orçamento é calculado.
- O cliente consulta o andamento por um código de acompanhamento e aprova ou rejeita o orçamento.
- A aprovação inicia a execução e baixa o estoque **na mesma transação**.
- A OS segue os status: Recebida → Em diagnóstico → Aguardando aprovação → Em execução → Finalizada → Entregue.
- A administração tem CRUDs, controle de estoque, listagem e detalhe de OS e o tempo médio de execução.

## Arquitetura

Monólito em camadas, organizado por contextos de domínio (DDD).

```mermaid
flowchart LR
    Api[Oficina.Api<br/>HTTP, JWT, Swagger] --> Application[Oficina.Application<br/>casos de uso e portas]
    Api --> Infrastructure[Oficina.Infrastructure<br/>EF Core, PostgreSQL, segurança]
    Infrastructure --> Application
    Application --> Domain[Oficina.Domain<br/>agregados e regras]
```

`Domain` não depende de nada, e um teste de arquitetura garante isso. Detalhes em
[docs/arquitetura/arquitetura.md](docs/arquitetura/arquitetura.md).

## Tecnologias

.NET 10 (LTS) e C# · ASP.NET Core · Entity Framework Core 10 · PostgreSQL 17 · JWT · Swagger (Swashbuckle) ·
xUnit · Testcontainers · coverlet · Docker e Docker Compose · GitHub Actions.

## Pré-requisitos

- Para executar: Docker com Docker Compose.
- Para desenvolver e testar: também o SDK do .NET 10. Os testes de integração precisam do Docker em execução.

## Execução

1. Crie o arquivo de configuração a partir do exemplo:

   ```powershell
   Copy-Item .env.example .env
   ```

2. Preencha as quatro variáveis do `.env`. Para gerar um valor aleatório (execute uma vez para cada segredo):

   ```powershell
   $b = New-Object byte[] 32; [Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($b); -join ($b | ForEach-Object { $_.ToString('x2') })
   ```

   No Linux ou macOS, use `openssl rand -hex 32`.

   | Variável | Regra |
   |---|---|
   | `POSTGRES_PASSWORD` | senha do banco, sem `;` |
   | `JWT_CHAVE` | mínimo de 32 bytes |
   | `ADMIN_EMAIL` | e-mail do administrador |
   | `ADMIN_SENHA` | mínimo de 12 caracteres |

3. Suba o ambiente:

   ```powershell
   docker compose up --build -d
   ```

A API fica em `http://localhost:8080` e `GET /health` responde `Healthy`. As migrations e o usuário
administrador são aplicados na inicialização. Para apagar tudo, inclusive os dados: `docker compose down -v`.

> A senha do PostgreSQL é definida quando o volume é criado. Se mudar `POSTGRES_PASSWORD` depois, recrie o volume.

### Depurar no VS Code (F5)

Para usar pontos de parada, a API roda fora do Docker e só o banco fica em um container. Requer o SDK do .NET 10 e
a extensão C#.

1. Preencha o `.env`, como acima.
2. Copie as credenciais para o *user-secrets* do .NET (uma vez, e sempre que mudar o `.env`):

   ```powershell
   powershell -ExecutionPolicy Bypass -File scripts/configurar-debug.ps1
   ```

   O script é para Windows. Em outros sistemas, use `dotnet user-secrets set` com as chaves
   `ConnectionStrings:Oficina` (porta 5433), `Jwt:Chave`, `Admin:Email` e `Admin:Senha`.
3. Abra a pasta do repositório no VS Code e pressione **F5**. O Swagger abre em `http://localhost:5266/swagger`.

O F5 sobe o banco em `127.0.0.1:5433` (`docker-compose.debug.yml`), compila e inicia a API. Encerrar a depuração
não para o banco; para isso, use `docker compose down`.

## Autenticação

Não há credenciais fixas no repositório: o administrador é o que você definiu em `ADMIN_EMAIL` e `ADMIN_SENHA`.

1. `POST /api/auth/login` com `{"email": "...", "senha": "..."}` devolve `token` e `expiraEm` (60 minutos).
2. Envie `Authorization: Bearer <token>` nas APIs administrativas. No Swagger, use o botão **Authorize** e cole
   só o token.

As APIs do cliente (`/api/acompanhamento/{codigo}`) não usam token. O `codigoAcompanhamento` é devolvido na
abertura da OS; para aprovar ou rejeitar, o cliente envia também o próprio CPF/CNPJ.

## Documentação da API

- Swagger UI: `http://localhost:8080/swagger`
- OpenAPI versionado: [docs/api/openapi.json](docs/api/openapi.json)
- Fluxo completo pronto para executar com a extensão REST Client do VS Code:
  [docs/api/roteiro-demo.http](docs/api/roteiro-demo.http)

| Área | Rotas |
|---|---|
| Autenticação | `POST /api/auth/login` |
| Clientes | `/api/clientes`, `POST /api/clientes/consulta` |
| Veículos | `/api/veiculos` |
| Serviços | `/api/servicos` |
| Peças, insumos e estoque | `/api/itens-estoque`, `.../{id}/entradas`, `.../{id}/ajustes`, `.../{id}/movimentacoes` |
| Ordens de serviço | `/api/ordens-servico`, `.../{id}/diagnostico`, `.../servicos`, `.../pecas`, `.../orcamento`, `.../finalizacao`, `.../entrega`, `.../encerramento-sem-execucao` |
| Métricas | `GET /api/metricas/tempo-medio-execucao` |
| Cliente (sem token) | `GET /api/acompanhamento/{codigo}`, `POST .../orcamento/aprovacao`, `POST .../orcamento/rejeicao` |

Erros seguem o formato `ProblemDetails`: 400 (dado inválido), 401 (sem autenticação), 404 (não encontrado),
409 (regra de negócio ou conflito) e 429 (excesso de requisições).

## Testes

```powershell
dotnet test
```

- `tests/Oficina.UnitTests`: domínio, casos de uso e dependências entre camadas.
- `tests/Oficina.IntegrationTests`: API real sobre um PostgreSQL descartável (Testcontainers), incluindo o fluxo
  completo da OS e aprovações concorrentes. Os segredos são gerados a cada execução.

Cobertura, com limite mínimo de 80% em `Domain` e `Application` (os domínios críticos):

```powershell
powershell -ExecutionPolicy Bypass -File scripts/cobertura.ps1
```

Resultado em [docs/qualidade/cobertura.md](docs/qualidade/cobertura.md). O CI aplica o mesmo limite.

## Segurança

Relatório e evidências em [docs/seguranca/relatorio-vulnerabilidades.md](docs/seguranca/relatorio-vulnerabilidades.md).
Para repetir a análise, com o ambiente no ar:

```powershell
powershell -ExecutionPolicy Bypass -File scripts/seguranca.ps1
```

## Banco de dados

**PostgreSQL**, porque a aprovação do orçamento precisa alterar OS e estoque em uma única transação ACID, o
domínio é relacional (cliente → veículo → OS → itens), e o banco oferece restrições de unicidade e de verificação
e a coluna `xmin` para concorrência otimista. Comparação completa em
[docs/arquitetura/decisao-banco-de-dados.md](docs/arquitetura/decisao-banco-de-dados.md).

## Estrutura de diretórios

```
src/
  Oficina.Domain/          agregados, objetos de valor, eventos e regras
  Oficina.Application/     casos de uso, DTOs e interfaces (portas)
  Oficina.Infrastructure/  EF Core, migrations, repositórios, JWT e notificação
  Oficina.Api/             controllers, tratamento de erros e configuração HTTP
tests/                     testes unitários e de integração
scripts/                   cobertura e análise de segurança
docs/
  ddd/                     Event Storming, diagramas, linguagem ubíqua e rastreabilidade
  arquitetura/             arquitetura e decisão do banco
  api/                     OpenAPI e roteiro de demonstração
  qualidade/               relatório de cobertura
  seguranca/               relatório de vulnerabilidades e evidências
```

Dentro de cada camada, as pastas seguem os contextos: `Cadastro`, `Catalogo`, `Estoque` e `Atendimento`.

## Documentação DDD

- [Event Storming](docs/ddd/event-storming.md)
- [Diagramas: contextos, agregados e estados](docs/ddd/diagramas.md)
- [Linguagem ubíqua e glossário](docs/ddd/linguagem-ubiqua.md)
- [Rastreabilidade entre documentação e código](docs/ddd/rastreabilidade.md)
- [Quadro no Miro](https://miro.com/app/board/uXjVEIQd2Oo=/)

## Vídeo da entrega

_Link a incluir após a publicação._

## Regras de negócio definidas pela equipe

O enunciado não define estes pontos:

1. **Rejeição:** não há sétimo status. A OS volta para *Em diagnóstico*. Se o cliente desistir, a oficina usa
   *encerrar sem execução* e depois registra a entrega.
2. **Estoque:** a baixa ocorre na aprovação, na mesma transação. Sem saldo, a aprovação inteira falha.
3. **Preço e orçamento:** o preço de cada item é fixado quando ele é incluído na OS. O orçamento é gerado ao
   concluir o diagnóstico, com esses preços, e não muda se o catálogo mudar. Para aplicar um preço novo antes de
   gerar o orçamento, remova o item e inclua-o de novo.
4. **Itens:** só mudam em *Recebida* ou *Em diagnóstico*.
5. **Acesso do cliente:** código aleatório de 128 bits para consultar; CPF/CNPJ também para decidir.
6. **Tempo médio:** da aprovação à finalização, apenas nas OS executadas.
7. **Exclusão:** física quando não há vínculo; com vínculo, é recusada com 409.

Sob concorrência, uma operação que leu dados desatualizados recebe 409 e deve ser repetida.

## Fora do escopo do MVP

- Autorização de reparos adicionais durante a execução.
- Fila de priorização, front-end ou aplicativo e envio real de e-mail ou SMS: o notificador registra em log, e o
  orçamento fica disponível na API de acompanhamento.
- Perfis além do administrador, refresh token, reserva de estoque e quantidades fracionadas.
- Cronometragem por serviço individual: o tempo médio é medido por OS (com filtro por serviço).
