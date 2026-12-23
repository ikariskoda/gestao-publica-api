# Gestão Pública — API de Solicitações de Serviços

API REST em **.NET 8 (ASP.NET Core)** para uma prefeitura receber e acompanhar solicitações de serviços públicos feitas por cidadãos — por exemplo: buraco na rua, lâmpada queimada, poda de árvore.

Projeto feito para a vaga de **Estágio em Desenvolvimento de Software da Top Solutions** (GovTech do RN, sistemas para instituições públicas). A API cobre o que a vaga pede: **.NET Core, API REST, SQL (Transact-SQL), HTML/JS/CSS, Git e Docker**.

## O que a API faz

- `GET /api/solicitacoes` — lista todas (com filtro `?status=Recebida`)
- `GET /api/solicitacoes/resumo` — quantas solicitações há em cada status
- `GET /api/solicitacoes/{id}` — busca uma solicitação
- `POST /api/solicitacoes` — abre uma nova solicitação (status inicial: Recebida)
- `PUT /api/solicitacoes/{id}/status` — muda o status (Recebida → EmAnálise → EmAtendimento → Concluída / Cancelada)
- `DELETE /api/solicitacoes/{id}` — remove uma solicitação

Ao abrir `http://localhost:5000` no navegador, aparece uma página simples em HTML/JS/CSS para criar solicitações, listar e mudar o status.

## Como rodar

```bash
dotnet run
```

A API sobe em `http://localhost:5000`. Na primeira execução ela cria `data/solicitacoes.json` com 3 exemplos.

Exemplo de teste:

```bash
curl http://localhost:5000/api/solicitacoes
curl -X POST http://localhost:5000/api/solicitacoes \
  -H "Content-Type: application/json" \
  -d '{"titulo":"Coleta de lixo atrasada","descricao":"Lixo acumulado há 3 dias na Rua B.","categoria":"Limpeza urbana","solicitante":"Carlos Lima"}'
```

## Banco de dados

Para rodar sem instalar nada, os dados ficam em um arquivo JSON (`data/solicitacoes.json`). O modelo é o mesmo do script **`database.sql`**, que mostra como ficaria em **SQL Server (Transact-SQL)**: criação da tabela, dados de exemplo e as consultas equivalentes aos endpoints da API (listar, filtrar por status, resumo por status, atualizar status).

## Docker

```bash
docker build -t gestao-publica-api .
docker run -p 8080:8080 gestao-publica-api
```

## Estrutura

```
.
├── Program.cs                  # Endpoints da API (Minimal API)
├── Models/Solicitacao.cs       # Modelo e status possíveis
├── Data/SolicitacaoStore.cs    # Persistência em JSON
├── wwwroot/index.html          # Front-end simples (HTML/JS/CSS)
├── database.sql                # Modelo e consultas em Transact-SQL
└── Dockerfile                  # Imagem Docker (multi-stage)
```

## Tecnologias

- .NET 8 / ASP.NET Core (Minimal API)
- C#
- Transact-SQL (SQL Server) — script `database.sql`
- HTML, CSS e JavaScript — front-end em `wwwroot/`
- Docker
