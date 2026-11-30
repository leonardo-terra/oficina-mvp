# Roteiro do vídeo (máximo 15 minutos; planejado: 14)

## Antes de gravar

- Gravar sobre a versão marcada pela tag da entrega (`git checkout v1.0.0-fase1`).
- Banco limpo: `docker compose down -v`, para o roteiro `.http` não encontrar dados repetidos.
- Abrir: o editor com o repositório, o quadro do Miro, um navegador e um terminal.
- **Não mostrar** o conteúdo do `.env`, senhas nem o token inteiro. Em tela, oculte o cabeçalho `Authorization`.
- O roteiro usa o `.env` de `docs/api/` (copie o seu para lá antes de começar a gravar).
- Fazer um teste de áudio e conferir se o texto na tela está legível em 1080p.

## Roteiro

| Tempo | Duração | O que mostrar | Pontos para falar |
|---|---:|---|---|
| 0:00 | 1:00 | Câmera ou slide inicial; README | Identificação de cada integrante. Problema da oficina e proposta do MVP |
| 1:00 | 2:00 | `docs/arquitetura/`, árvore de `src/`, teste de arquitetura | Monólito em camadas, dependências para o domínio, pastas por contexto. PostgreSQL: transação da aprovação, integridade, restrições e `xmin` |
| 3:00 | 3:00 | Quadro do Miro e `docs/ddd/` | Event Storming dos três fluxos, atores, comandos, eventos e políticas. Agregados, entidades, objetos de valor, bounded contexts, linguagem ubíqua. Abrir `OrdemServico.cs` ao lado da rastreabilidade |
| 6:00 | 1:30 | Terminal e Swagger | `docker compose up --build -d`, `/health`, Swagger. Chamada sem token → 401; login; autorizar |
| 7:30 | 4:00 | `docs/api/roteiro-demo.http` | Ver sequência abaixo |
| 11:30 | 1:30 | `dotnet test` e `docs/qualidade/cobertura.md` | Unitários, integração com Testcontainers, concorrência e o limite de 80% no CI. Rodar os testes antes e cortar a espera |
| 13:00 | 1:00 | `docs/seguranca/relatorio-vulnerabilidades.md` | Ferramentas, resultado, o que foi corrigido e os riscos aceitos |

## Sequência da demonstração (bloco das 7:30)

| Passos do `.http` | Mostrar |
|---|---|
| 1–5 | Login; cliente identificado por CPF; serviço, peça e insumo com saldo |
| 6–7 | Abertura da OS com cadastro do veículo; cliente consulta sem token: **Recebida** |
| 8–10 | **Em diagnóstico**; inclusão de peça e insumo |
| 11–12 | Orçamento calculado (347,50): **Aguardando aprovação** |
| 13–15 | Cliente aprova: **Em execução**; saldo baixado e movimentação ligada à OS |
| 16–17 | **Finalizada** e **Entregue** |
| 18–20 | Detalhe, listagem por status e tempo médio de execução |
| 21 | Sem token, a API administrativa responde 401 |

Se sobrar tempo: tentar um CPF inválido (400) e aprovar duas vezes (409).

## Conferência depois de publicar

- Visibilidade **Pública** no YouTube (não "Não listado").
- Duração de até 15 minutos.
- Abrir o link em janela anônima e ouvir um trecho do início, do meio e do fim.
