# Gestão Pública — API de Solicitações de Serviços

API REST em **.NET 8 (ASP.NET Core)** para uma prefeitura receber e acompanhar
solicitações de serviços públicos feitas por cidadãos — por exemplo: buraco na rua,
lâmpada queimada, poda de árvore.

Projeto feito para a vaga de **Estágio em Desenvolvimento de Software da Top
Solutions** (GovTech do RN, sistemas para instituições públicas). A API cobre o que a
vaga pede: **.NET Core, API REST, SQL (Transact-SQL), HTML/JS/CSS, Git e Docker**.

> **Em linguagem simples:** imagine o 156 da prefeitura em forma de programa. O
> cidadão abre um pedido ("tem um buraco na minha rua"), a prefeitura acompanha o
> pedido mudando o status (Recebida → Em análise → Em atendimento → Concluída) e
> qualquer pessoa pode consultar quantos pedidos há em cada etapa.

## O que a API faz

| Método | Rota | O que faz |
|---|---|---|
| `GET` | `/api/solicitacoes` | Lista todas as solicitações (com filtro `?status=Recebida`) |
| `GET` | `/api/solicitacoes/resumo` | Quantas solicitações há em cada status |
| `GET` | `/api/solicitacoes/{id}` | Busca uma solicitação pelo número |
| `POST` | `/api/solicitacoes` | Abre uma nova solicitação (status inicial: Recebida) |
| `PUT` | `/api/solicitacoes/{id}/status` | Muda o status de uma solicitação |
| `DELETE` | `/api/solicitacoes/{id}` | Remove uma solicitação |

Ao abrir `http://localhost:5000` no navegador, aparece uma página simples em
HTML/JS/CSS para criar solicitações, listar e mudar o status — sem precisar usar o
terminal.

## Fluxo de status

Toda solicitação nasce como `Recebida` e anda assim:

```
Recebida → EmAnalise → EmAtendimento → Concluida
   └───────────→ Cancelada (a qualquer momento)
```

Status válidos: `Recebida`, `EmAnalise`, `EmAtendimento`, `Concluida`, `Cancelada`.
Enviar um status fora dessa lista devolve erro `400` com a lista de status válidos.

## Tecnologias

- **.NET 8 / ASP.NET Core** (Minimal API)
- **C#**
- **Transact-SQL (SQL Server)** — script `database.sql`
- **HTML, CSS e JavaScript** — front-end em `wwwroot/`
- **Docker**

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download) (para rodar com `dotnet run`)
- Ou [Docker](https://www.docker.com/) (para rodar com o Dockerfile, sem instalar o .NET)

## Como rodar

```bash
# 1. Clone o repositório
git clone https://github.com/ikariskoda/gestao-publica-api.git
cd gestao-publica-api

# 2. Rode a API
dotnet run
```

A API sobe em `http://localhost:5000`. Na primeira execução ela cria
`data/solicitacoes.json` com 3 exemplos. Abra `http://localhost:5000` no navegador
para usar a página de solicitações.

## Como usar (exemplos com curl)

### Listar todas as solicitações

```bash
curl http://localhost:5000/api/solicitacoes
```

Para filtrar por status:

```bash
curl "http://localhost:5000/api/solicitacoes?status=Recebida"
```

### Ver o resumo por status

```bash
curl http://localhost:5000/api/solicitacoes/resumo
```

### Buscar uma solicitação

```bash
curl http://localhost:5000/api/solicitacoes/1
```

Se o número não existir, a API devolve `404` com
`{"erro": "Solicitação não encontrada."}`.

### Abrir uma nova solicitação

```bash
curl -X POST http://localhost:5000/api/solicitacoes \
  -H "Content-Type: application/json" \
  -d '{"titulo":"Coleta de lixo atrasada","descricao":"Lixo acumulado há 3 dias na Rua B.","categoria":"Limpeza urbana","solicitante":"Carlos Lima"}'
```

Resposta (`201 Created`): a solicitação criada, já com `id`, `status: "Recebida"` e
a data de criação. Título, descrição, categoria e solicitante são obrigatórios —
faltar um deles devolve erro `400`.

### Mudar o status

```bash
curl -X PUT http://localhost:5000/api/solicitacoes/1/status \
  -H "Content-Type: application/json" \
  -d '{"status":"EmAtendimento"}'
```

### Remover uma solicitação

```bash
curl -X DELETE http://localhost:5000/api/solicitacoes/1
```

Resposta: `204 No Content` (sem corpo). Se não existir, devolve `404`.

## O que a API recebe e devolve

Uma solicitação tem estes campos:

| Campo | Tipo | Significado |
|---|---|---|
| `id` | número | Identificador único, gerado pela API |
| `titulo` | texto | Resumo curto do problema (obrigatório) |
| `descricao` | texto | Detalhes do problema (obrigatório) |
| `categoria` | texto | Ex.: Limpeza urbana, Iluminação, Vias públicas (obrigatório) |
| `solicitante` | texto | Nome de quem abriu a solicitação (obrigatório) |
| `status` | texto | Recebida, EmAnalise, EmAtendimento, Concluida ou Cancelada |
| `criadaEm` | data/hora | Quando a solicitação foi aberta |
| `atualizadaEm` | data/hora | Última mudança (ou vazio, se nunca mudou) |

Exemplo de solicitação criada:

```json
{
  "id": 4,
  "titulo": "Coleta de lixo atrasada",
  "descricao": "Lixo acumulado há 3 dias na Rua B.",
  "categoria": "Limpeza urbana",
  "solicitante": "Carlos Lima",
  "status": "Recebida",
  "criadaEm": "2026-12-18T10:00:00",
  "atualizadaEm": null
}
```

## Banco de dados

Para rodar sem instalar nada, os dados ficam em um arquivo JSON
(`data/solicitacoes.json`). O modelo é o mesmo do script **`database.sql`**, que
mostra como ficaria em **SQL Server (Transact-SQL)**: criação da tabela, dados de
exemplo e as consultas equivalentes aos endpoints da API (listar, filtrar por
status, resumo por status, atualizar status).

## Docker

```bash
docker build -t gestao-publica-api .
docker run -p 8080:8080 gestao-publica-api
```

A API fica disponível em `http://localhost:8080`.

## Estrutura

```
.
├── Program.cs                  # Endpoints da API (Minimal API)
├── Models/Solicitacao.cs       # Modelo, status possíveis e DTOs de entrada
├── Data/SolicitacaoStore.cs    # Persistência em JSON
├── wwwroot/index.html          # Front-end simples (HTML/JS/CSS)
├── database.sql                # Modelo e consultas em Transact-SQL
├── data/solicitacoes.json      # Dados (criado na primeira execução, com 3 exemplos)
├── Dockerfile                  # Imagem Docker (multi-stage)
└── README.md                   # Esta documentação
```

## Minha participação

Projeto desenvolvido por mim, do zero: modelo de dados e fluxo de status, endpoints
da API em ASP.NET Core Minimal API, persistência em JSON, front-end em HTML/JS/CSS,
script SQL Server com o mesmo modelo e as consultas equivalentes, e Dockerfile
multi-stage. A API foi testada com `curl` em todos os endpoints (listar, filtrar,
buscar, criar, mudar status e remover), incluindo os erros 400 e 404.

## Autor

**Erik Luan Rodrigues Florêncio** — estudante de Ciência da Computação (UFCG) e de
Análise e Desenvolvimento de Sistemas (IF Goiano EaD). Projeto de portfólio em .NET,
API REST e SQL.
