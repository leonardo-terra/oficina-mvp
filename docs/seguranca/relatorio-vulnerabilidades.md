# Relatório de análise de vulnerabilidades

- **Data:** 30/11/2026
- **Commit analisado:** `ec553aa`
- **Como reproduzir:** `docker compose up --build -d` e depois `scripts/seguranca.ps1`
- **Evidências brutas:** pasta [`evidencias/`](evidencias/)

## Ferramentas

| Ferramenta | Versão | O que analisa |
|---|---|---|
| `dotnet list package --vulnerable --include-transitive` | SDK 10.0 | Dependências NuGet, diretas e transitivas |
| Trivy | 0.76.2 | Imagem da API (pacotes e segredos) e código versionado (dependências, segredos e configuração) |
| Gitleaks | 8.30.1 | Segredos em todo o histórico do git |
| OWASP ZAP (`zap-api-scan.py`) | 2.17.1 | Varredura ativa da API em execução, autenticada como administrador, a partir do OpenAPI |

As imagens dos scanners são fixadas por digest no script. O Trivy teve releases comprometidas em março de 2026
(aviso `GHSA-69fq-xp46-6x23`); a versão usada é posterior e está fora das faixas afetadas.

## Resultado final

| Análise | Crítico | Alto | Médio | Baixo |
|---|---:|---:|---:|---:|
| Dependências NuGet | 0 | 0 | 0 | 0 |
| Trivy: imagem | 0 | 0 | 0 | 1 |
| Trivy: código e Dockerfile | 0 | 0 | 0 | 1 |
| Gitleaks (histórico) | nenhum segredo encontrado | | | |
| OWASP ZAP | 0 | 0 | 0 | 1 |

No ZAP, 120 regras passaram, nenhuma falhou e uma gerou aviso. A autenticação funcionou durante a varredura:
as respostas 4xx do relatório são 404, 400, 409, 405 e 429, provocadas pelos dados sintéticos e pelo limite de
requisições, e a varredura criou registros pelas APIs administrativas.

## Correções feitas

| Achado na primeira análise | Severidade | Correção |
|---|---|---|
| 24 vulnerabilidades em pacotes da imagem base Ubuntu, nenhuma com correção publicada | 18 médias, 6 baixas | Troca para `aspnet:10.0-noble-chiseled-extra`, sem shell nem gerenciador de pacotes. Restou 1, baixa |
| Cabeçalho `X-Content-Type-Options` ausente (ZAP 10021) | Baixa | Todas as respostas enviam `nosniff` |
| Cabeçalho `Cross-Origin-Resource-Policy` ausente (ZAP 90004) | Baixa | Todas as respostas enviam `same-origin` |

As rotas `/api` também passaram a responder com `Cache-Control: no-store`, porque trazem dados pessoais.
O teste `Respostas_trazem_cabecalhos_de_seguranca` protege essas correções.

## Riscos aceitos

| Achado | Severidade | Justificativa |
|---|---|---|
| `CVE-2025-5222` em `libicu74` na imagem | Baixa | Sem versão corrigida publicada. A falha está na compilação de pacotes de recursos do ICU, que a aplicação não faz. Reavaliar a cada atualização da imagem base |
| `DS-0026`: Dockerfile sem `HEALTHCHECK` | Baixa | A imagem não tem shell nem cliente HTTP. A aplicação expõe `GET /health` para o orquestrador |
| ZAP 100001: tipo de conteúdo inesperado | Baixa | São as páginas HTML do Swagger UI, não respostas da API. Pode ser desligado com `Swagger__Habilitado=false` |

## Proteções na aplicação

- Autorização negada por padrão; só são anônimos o login, o acompanhamento do cliente, `/health` e o Swagger.
- JWT com emissor, audiência, assinatura, algoritmo e validade conferidos; a aplicação não sobe com chave curta.
- Senha do administrador armazenada com `PasswordHasher` (PBKDF2).
- Limite de requisições por IP no login e nas APIs do cliente.
- Acompanhamento por código aleatório de 128 bits; decisões exigem também o CPF/CNPJ, e erros de código e de
  documento respondem de forma idêntica.
- Resposta pública sem dados pessoais nem identificadores internos; CPF/CNPJ fora de URLs e de logs.
- Consultas parametrizadas pelo EF Core e erros sem detalhes internos.
- Container sem privilégios; banco sem porta publicada; API publicada apenas em `127.0.0.1`.
- Segredos só em variáveis de ambiente.

## Limitações e pontos para produção

- A varredura é automatizada; não substitui um teste de intrusão.
- O ambiente local usa HTTP. Em produção, a API precisa ficar atrás de um proxy com TLS. Atrás de um proxy, o
  limite por IP também precisa considerar os cabeçalhos encaminhados.
- Há um único perfil (administrador), sem revogação de tokens antes do vencimento.
