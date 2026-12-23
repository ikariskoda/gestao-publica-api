namespace GestaoPublica.Api.Models;

/// <summary>
/// Status possíveis de uma solicitação, do recebimento até a conclusão.
/// </summary>
public static class StatusSolicitacao
{
    public const string Recebida = "Recebida";
    public const string EmAnalise = "EmAnalise";
    public const string EmAtendimento = "EmAtendimento";
    public const string Concluida = "Concluida";
    public const string Cancelada = "Cancelada";

    public static readonly string[] Todos = [Recebida, EmAnalise, EmAtendimento, Concluida, Cancelada];
}

/// <summary>
/// Uma solicitação de serviço público feita por um cidadão ao município.
/// Exemplo: buraco na rua, lâmpada queimada, poda de árvore.
/// </summary>
public record Solicitacao(
    int Id,
    string Titulo,
    string Descricao,
    string Categoria,
    string Solicitante,
    string Status,
    DateTime CriadaEm,
    DateTime? AtualizadaEm
);

/// <summary>Dados enviados pelo cidadão para abrir uma solicitação.</summary>
public record NovaSolicitacao(string Titulo, string Descricao, string Categoria, string Solicitante);

/// <summary>Dados enviados para mudar o status de uma solicitação.</summary>
public record AtualizarStatus(string Status);
