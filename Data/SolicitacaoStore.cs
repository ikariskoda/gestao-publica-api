using System.Text.Json;
using GestaoPublica.Api.Models;

namespace GestaoPublica.Api.Data;

/// <summary>
/// Guarda as solicitações em um arquivo JSON local (data/solicitacoes.json).
/// É uma persistência simples para o projeto de estudo: o modelo de dados
/// é o mesmo do script database.sql, que mostra como ficaria em SQL Server.
/// </summary>
public class SolicitacaoStore
{
    private readonly string _arquivo;
    private readonly object _trava = new();
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public SolicitacaoStore(string arquivo)
    {
        _arquivo = arquivo;
        Directory.CreateDirectory(Path.GetDirectoryName(_arquivo)!);
        if (!File.Exists(_arquivo))
        {
            Salvar(ExemplosIniciais());
        }
    }

    public List<Solicitacao> Listar(string? status = null, string? categoria = null, int pagina = 1, int limite = 50)
    {
        var todas = Carregar();

        if (!string.IsNullOrWhiteSpace(status))
        {
            todas = todas
                .Where(s => s.Status.Equals(status, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        if (!string.IsNullOrWhiteSpace(categoria))
        {
            todas = todas
                .Where(s => s.Categoria.Equals(categoria, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        return todas.Skip((pagina - 1) * limite).Take(limite).ToList();
    }

    public Solicitacao? Buscar(int id) => Carregar().FirstOrDefault(s => s.Id == id);

    public Solicitacao Criar(NovaSolicitacao dados)
    {
        lock (_trava)
        {
            var todas = Carregar();
            var proximoId = todas.Count == 0 ? 1 : todas.Max(s => s.Id) + 1;
            var nova = new Solicitacao(
                proximoId,
                dados.Titulo.Trim(),
                dados.Descricao.Trim(),
                dados.Categoria.Trim(),
                dados.Solicitante.Trim(),
                StatusSolicitacao.Recebida,
                DateTime.Now,
                null);
            todas.Add(nova);
            Salvar(todas);
            return nova;
        }
    }

    public Solicitacao? Atualizar(int id, NovaSolicitacao dados)
    {
        lock (_trava)
        {
            var todas = Carregar();
            var indice = todas.FindIndex(s => s.Id == id);
            if (indice < 0)
            {
                return null;
            }

            var atual = todas[indice];
            var atualizada = atual with
            {
                Titulo = dados.Titulo.Trim(),
                Descricao = dados.Descricao.Trim(),
                Categoria = dados.Categoria.Trim(),
                Solicitante = dados.Solicitante.Trim(),
                AtualizadaEm = DateTime.Now
            };
            todas[indice] = atualizada;
            Salvar(todas);
            return atualizada;
        }
    }

    public Solicitacao? AtualizarStatus(int id, string novoStatus)
    {
        lock (_trava)
        {
            var todas = Carregar();
            var indice = todas.FindIndex(s => s.Id == id);
            if (indice < 0)
            {
                return null;
            }

            var atual = todas[indice];
            var atualizada = atual with { Status = novoStatus, AtualizadaEm = DateTime.Now };
            todas[indice] = atualizada;
            Salvar(todas);
            return atualizada;
        }
    }

    public bool Excluir(int id)
    {
        lock (_trava)
        {
            var todas = Carregar();
            var removidos = todas.RemoveAll(s => s.Id == id);
            if (removidos == 0)
            {
                return false;
            }

            Salvar(todas);
            return true;
        }
    }

    public Dictionary<string, int> ResumoPorStatus()
    {
        var resumo = StatusSolicitacao.Todos.ToDictionary(s => s, _ => 0);
        foreach (var s in Carregar())
        {
            resumo[s.Status] = resumo.GetValueOrDefault(s.Status) + 1;
        }

        return resumo;
    }

    private List<Solicitacao> Carregar()
    {
        lock (_trava)
        {
            var json = File.ReadAllText(_arquivo);
            return JsonSerializer.Deserialize<List<Solicitacao>>(json) ?? [];
        }
    }

    private void Salvar(List<Solicitacao> todas)
    {
        var json = JsonSerializer.Serialize(todas, JsonOptions);
        File.WriteAllText(_arquivo, json);
    }

    private static List<Solicitacao> ExemplosIniciais() =>
    [
        new(1, "Buraco na Rua das Flores", "Buraco grande no asfalto em frente ao nº 120, risco para carros e pedestres.", "Infraestrutura", "Maria da Silva", StatusSolicitacao.EmAtendimento, DateTime.Now.AddDays(-5), DateTime.Now.AddDays(-2)),
        new(2, "Lâmpada queimada na Praça Central", "Poste apagado há uma semana na praça, local ficou escuro à noite.", "Iluminação pública", "João Pereira", StatusSolicitacao.Recebida, DateTime.Now.AddDays(-1), null),
        new(3, "Poda de árvore na Av. Principal", "Galhos encostando na fiação elétrica, risco de queda e curto-circuito.", "Meio ambiente", "Ana Souza", StatusSolicitacao.Concluida, DateTime.Now.AddDays(-12), DateTime.Now.AddDays(-3)),
    ];
}
