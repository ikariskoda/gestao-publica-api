using GestaoPublica.Api.Data;
using GestaoPublica.Api.Models;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Serve o front-end simples em wwwroot/index.html
app.UseDefaultFiles();
app.UseStaticFiles();

var store = new SolicitacaoStore("data/solicitacoes.json");

// GET /api/solicitacoes — lista todas; ?status=Recebida filtra por status
app.MapGet("/api/solicitacoes", (string? status) => Results.Ok(store.Listar(status)));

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
