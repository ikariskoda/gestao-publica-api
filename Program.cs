using GestaoPublica.Api.Data;
using GestaoPublica.Api.Models;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Serve o front-end simples em wwwroot/index.html
app.UseDefaultFiles();
app.UseStaticFiles();

var store = new SolicitacaoStore("data/solicitacoes.json");

// GET /api/solicitacoes — lista todas; filtros ?status= e ?categoria=, paginação ?pagina= e ?limite=
app.MapGet("/api/solicitacoes", (string? status, string? categoria, string? pagina, string? limite) =>
{
    var paginaNumero = 1;
    var limiteNumero = 50;

    if (pagina is not null && (!int.TryParse(pagina, out paginaNumero) || paginaNumero < 1))
    {
        return Results.BadRequest(new { erro = "O parâmetro 'pagina' deve ser um número inteiro maior que zero." });
    }

    if (limite is not null && (!int.TryParse(limite, out limiteNumero) || limiteNumero < 1))
    {
        return Results.BadRequest(new { erro = "O parâmetro 'limite' deve ser um número inteiro maior que zero." });
    }

    return Results.Ok(store.Listar(status, categoria, paginaNumero, limiteNumero));
});

// GET /api/solicitacoes/resumo — quantas solicitações há em cada status
app.MapGet("/api/solicitacoes/resumo", () => Results.Ok(store.ResumoPorStatus()));

// GET /api/solicitacoes/{id} — busca uma solicitação
app.MapGet("/api/solicitacoes/{id:int}", (int id) =>
    store.Buscar(id) is { } solicitacao
        ? Results.Ok(solicitacao)
        : Results.NotFound(new { erro = "Solicitação não encontrada." }));

// POST /api/solicitacoes — abre uma nova solicitação (status inicial: Recebida)
app.MapPost("/api/solicitacoes", (NovaSolicitacao dados) =>
{
    if (string.IsNullOrWhiteSpace(dados.Titulo) ||
        string.IsNullOrWhiteSpace(dados.Descricao) ||
        string.IsNullOrWhiteSpace(dados.Categoria) ||
        string.IsNullOrWhiteSpace(dados.Solicitante))
    {
        return Results.BadRequest(new { erro = "Título, descrição, categoria e solicitante são obrigatórios." });
    }

    var criada = store.Criar(dados);
    return Results.Created($"/api/solicitacoes/{criada.Id}", criada);
});

// PUT /api/solicitacoes/{id} — atualiza título, descrição, categoria e solicitante; o status não muda
app.MapPut("/api/solicitacoes/{id:int}", (int id, NovaSolicitacao dados) =>
{
    if (string.IsNullOrWhiteSpace(dados.Titulo) ||
        string.IsNullOrWhiteSpace(dados.Descricao) ||
        string.IsNullOrWhiteSpace(dados.Categoria) ||
        string.IsNullOrWhiteSpace(dados.Solicitante))
    {
        return Results.BadRequest(new { erro = "Título, descrição, categoria e solicitante são obrigatórios." });
    }

    return store.Atualizar(id, dados) is { } atualizada
        ? Results.Ok(atualizada)
        : Results.NotFound(new { erro = "Solicitação não encontrada." });
});

// PUT /api/solicitacoes/{id}/status — muda o status (ex.: Recebida -> EmAtendimento)
app.MapPut("/api/solicitacoes/{id:int}/status", (int id, AtualizarStatus dados) =>
{
    if (!StatusSolicitacao.Todos.Contains(dados.Status))
    {
        return Results.BadRequest(new
        {
            erro = "Status inválido.",
            validos = StatusSolicitacao.Todos,
        });
    }

    return store.AtualizarStatus(id, dados.Status) is { } atualizada
        ? Results.Ok(atualizada)
        : Results.NotFound(new { erro = "Solicitação não encontrada." });
});

// DELETE /api/solicitacoes/{id} — remove uma solicitação
app.MapDelete("/api/solicitacoes/{id:int}", (int id) =>
    store.Excluir(id)
        ? Results.NoContent()
        : Results.NotFound(new { erro = "Solicitação não encontrada." }));

app.Run();
