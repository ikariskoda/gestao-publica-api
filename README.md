# Gestão Pública, API de Solicitações de Serviços

API REST em .NET 8 para uma prefeitura receber e acompanhar solicitações de serviços
públicos feitas por cidadãos. Buraco na rua, lâmpada queimada, poda de árvore. O
cidadão abre o pedido, a prefeitura acompanha o andamento mudando o status e qualquer
pessoa pode consultar quantos pedidos existem em cada etapa.

Fiz o projeto para a vaga de Estágio em Desenvolvimento de Software da Top Solutions,
GovTech do RN que faz sistemas para instituições públicas. A API cobre o que a vaga
pede: .NET Core, API REST, SQL (Transact-SQL), HTML, JS, CSS, Git e Docker.

## Rodando o projeto

Com o .NET 8 SDK instalado:

```bash
git clone https://github.com/ikariskoda/gestao-publica-api.git
cd gestao-publica-api
dotnet run
```

A API sobe em `http://localhost:5000`. Na primeira execução ela cria
`data/solicitacoes.json` com 3 exemplos. Abrindo `http://localhost:5000` no navegador
aparece uma página simples para criar solicitações, listar e mudar o status, sem
precisar usar o terminal.

Com Docker, sem instalar o .NET:

```bash
docker build -t gestao-publica-api .
docker run -p 8080:8080 gestao-publica-api
```

Aí a API fica em `http://localhost:8080`.

## Endpoints

| Método | Rota | O que faz |
|---|---|---|
| `GET` | `/api/solicitacoes` | Lista as solicitações, com filtros e paginação |
| `GET` | `/api/solicitacoes/resumo` | Quantas solicitações há em cada status |
| `GET` | `/api/solicitacoes/{id}` | Busca uma solicitação pelo número |
| `POST` | `/api/solicitacoes` | Abre uma nova solicitação (status inicial Recebida) |
| `PUT` | `/api/solicitacoes/{id}` | Edita título, descrição, categoria e solicitante |
| `PUT` | `/api/solicitacoes/{id}/status` | Muda o status de uma solicitação |
| `DELETE` | `/api/solicitacoes/{id}` | Remove uma solicitação |

### Listar e filtrar

```bash
curl http://localhost:5000/api/solicitacoes
curl "http://localhost:5000/api/solicitacoes?status=Recebida"
curl "http://localhost:5000/api/solicitacoes?categoria=Limpeza urbana"
curl "http://localhost:5000/api/solicitacoes?status=Recebida&categoria=Iluminação pública"
```

Os filtros de status e categoria não diferenciam maiúsculas de minúsculas e podem
ser combinados. A resposta é sempre uma lista, mesmo quando o filtro não acha nada
(aí vem uma lista vazia).

### Paginação

```bash
curl "http://localhost:5000/api/solicitacoes?pagina=1&limite=10"
curl "http://localhost:5000/api/solicitacoes?pagina=2&limite=10"
```

Sem informar nada, a API devolve a página 1 com limite de 50. `pagina` e `limite`
precisam ser números inteiros maiores que zero. Qualquer outro valor devolve erro
400:

```json
{"erro": "O parâmetro 'pagina' deve ser um número inteiro maior que zero."}
```

### Resumo por status

```bash
curl http://localhost:5000/api/solicitacoes/resumo
```

```json
{"Recebida":1,"EmAnalise":0,"EmAtendimento":1,"Concluida":1,"Cancelada":0}
```

### Buscar uma solicitação

```bash
curl http://localhost:5000/api/solicitacoes/1
```

Se o número não existir, devolve 404:

```json
{"erro": "Solicitação não encontrada."}
```

### Abrir uma solicitação

```bash
curl -X POST http://localhost:5000/api/solicitacoes \
  -H "Content-Type: application/json" \
  -d '{"titulo":"Coleta de lixo atrasada","descricao":"Lixo acumulado há 3 dias na Rua B.","categoria":"Limpeza urbana","solicitante":"Carlos Lima"}'
```

Resposta `201 Created` com a solicitação criada, já com `id`, `status: "Recebida"`
e a data de criação. Título, descrição, categoria e solicitante são obrigatórios.
Faltar um deles, ou mandar um deles vazio, devolve erro 400:

```json
{"erro": "Título, descrição, categoria e solicitante são obrigatórios."}
```

### Editar uma solicitação

```bash
curl -X PUT http://localhost:5000/api/solicitacoes/4 \
  -H "Content-Type: application/json" \
  -d '{"titulo":"Coleta de lixo atrasada","descricao":"Lixo acumulado há 4 dias, com mau cheiro.","categoria":"Limpeza urbana","solicitante":"Carlos Lima Silva"}'
```

O PUT atualiza título, descrição, categoria e solicitante, e registra a data da
edição em `atualizadaEm`. O status não muda aqui. A validação é a mesma do POST, e
um id que não existe devolve 404 com `{"erro": "Solicitação não encontrada."}`.

### Mudar o status

```bash
curl -X PUT http://localhost:5000/api/solicitacoes/1/status \
  -H "Content-Type: application/json" \
  -d '{"status":"EmAtendimento"}'
```

Um status fora da lista de válidos devolve erro 400 com a lista de status aceitos:

```json
{"erro": "Status inválido.", "validos": ["Recebida", "EmAnalise", "EmAtendimento", "Concluida", "Cancelada"]}
```

### Remover uma solicitação

```bash
curl -X DELETE http://localhost:5000/api/solicitacoes/1
```

Resposta `204 No Content`, sem corpo. Se não existir, devolve 404.

## Formato dos dados

Uma solicitação tem estes campos:

| Campo | Tipo | Significado |
|---|---|---|
| `id` | número | Identificador único, gerado pela API |
| `titulo` | texto | Resumo curto do problema (obrigatório) |
| `descricao` | texto | Detalhes do problema (obrigatório) |
| `categoria` | texto | Ex.: Limpeza urbana, Iluminação pública, Infraestrutura (obrigatório) |
| `solicitante` | texto | Nome de quem abriu a solicitação (obrigatório) |
| `status` | texto | Recebida, EmAnalise, EmAtendimento, Concluida ou Cancelada |
| `criadaEm` | data e hora | Quando a solicitação foi aberta |
| `atualizadaEm` | data e hora | Última mudança, ou vazio se nunca mudou |

Exemplo de solicitação:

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

## Status

Toda solicitação nasce como `Recebida` e anda assim:

```
Recebida -> EmAnalise -> EmAtendimento -> Concluida
   └───────────> Cancelada (a qualquer momento)
```

Só esses cinco status existem. Quem muda o status é o endpoint
`PUT /api/solicitacoes/{id}/status`. O PUT de edição não mexe no status.

## Onde ficam os dados

Para rodar sem instalar banco nenhum, os dados ficam num arquivo JSON
(`data/solicitacoes.json`). É uma persistência simples, com trava para escrita, que
serve para o projeto rodar em qualquer lugar.

O modelo é o mesmo do script `database.sql`, que mostra como ficaria em SQL Server
(Transact-SQL), o banco usado nas instituições públicas atendidas pela Top Solutions:
criação da tabela, dados de exemplo e as consultas equivalentes aos endpoints da API
(listar, filtrar por status, buscar por categoria, resumo por status, atualizar
status e editar uma solicitação). Para executar, SQL Server Management Studio (SSMS)
ou sqlcmd.

## Arquivos do projeto

```
.
├── Program.cs                  # Endpoints da API (Minimal API)
├── Models/Solicitacao.cs       # Modelo, status possíveis e dados de entrada
├── Data/SolicitacaoStore.cs    # Persistência em JSON (listar, buscar, criar, editar, excluir, resumo)
├── wwwroot/index.html          # Página simples em HTML, JS e CSS
├── database.sql                # Modelo e consultas em Transact-SQL
├── data/solicitacoes.json      # Dados, criado na primeira execução com 3 exemplos
├── Dockerfile                  # Imagem Docker multi-stage
└── README.md                   # Esta documentação
```

## Tecnologias

- .NET 8 / ASP.NET Core (Minimal API)
- C#
- Transact-SQL (SQL Server), script `database.sql`
- HTML, CSS e JavaScript, front-end em `wwwroot/`
- Docker

## Autor

**Erik Luan Rodrigues Florêncio**, estudante de Ciência da Computação (UFCG) e de
Análise e Desenvolvimento de Sistemas (IF Goiano EaD). Projeto de portfólio em .NET,
API REST e SQL.
