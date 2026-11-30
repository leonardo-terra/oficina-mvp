# Decisão: banco de dados

**Escolhido:** PostgreSQL 17, acessado com Entity Framework Core (Npgsql).

## O que o domínio exige

1. **Atomicidade entre agregados:** aprovar um orçamento muda a OS, o histórico, os saldos de várias peças e as
   movimentações. Ou tudo é gravado, ou nada.
2. **Integridade referencial:** um veículo pertence a um cliente; uma OS aponta para ambos; itens usados em OS não
   podem sumir.
3. **Unicidade:** CPF/CNPJ, placa, código do item, nome do serviço (sem diferenciar maiúsculas) e código de
   acompanhamento.
4. **Concorrência:** duas aprovações disputando a última peça não podem deixar o saldo errado.
5. **Consultas:** listagem com junções, filtro por status e média de tempo de execução.

## Como o PostgreSQL atende

| Necessidade | Recurso usado |
|---|---|
| Atomicidade | Transações ACID |
| Integridade | Chaves estrangeiras com `ON DELETE RESTRICT` |
| Unicidade | Índices `UNIQUE`, inclusive sobre `lower("Nome")` |
| Última barreira do estoque | `CHECK ("Saldo" >= 0)` |
| Concorrência otimista | Coluna de sistema `xmin`, sem coluna extra |
| Valores monetários | `numeric(12,2)`, sem erro de ponto flutuante |
| Integração e testes | Provedor maduro para EF Core e imagem leve para Docker e Testcontainers |
| Custo | Código aberto |

## Alternativas consideradas

| Alternativa | Por que não |
|---|---|
| Banco de documentos (ex.: MongoDB) | A OS caberia bem em um documento, mas estoque, clientes e veículos são compartilhados. A aprovação precisaria de transações entre documentos, e integridade referencial e restrições passariam a ser responsabilidade da aplicação |
| SQL Server | Atende os requisitos, com mais custo de licença e imagem maior para este MVP |
| MySQL/MariaDB | Atende em boa parte; o PostgreSQL oferece índices por expressão e `xmin`, usados aqui |
| SQLite | Simples, mas limitado para escrita concorrente e distante de um ambiente de produção |

## O que se perde com a escolha

- Mudanças de esquema exigem migrations.
- Ler uma OS completa envolve várias tabelas (mitigado com *split queries* do EF Core).
- Escalar escrita horizontalmente é mais difícil que em bancos distribuídos, o que não é uma necessidade de uma
  oficina de médio porte.
