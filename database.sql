-- ============================================================
-- database.sql — Modelo de dados em Transact-SQL (SQL Server)
-- ============================================================
-- Este script mostra como o modelo usado pela API (que guarda os
-- dados em JSON para rodar sem depender de um banco instalado)
-- ficaria em SQL Server, o banco usado nas instituições públicas
-- atendidas pela Top Solutions.
-- Para executar: SQL Server Management Studio (SSMS) ou sqlcmd.
-- ============================================================

CREATE DATABASE GestaoPublica;
GO
USE GestaoPublica;
GO

CREATE TABLE Solicitacoes (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Titulo NVARCHAR(200) NOT NULL,
    Descricao NVARCHAR(1000) NOT NULL,
    Categoria NVARCHAR(100) NOT NULL,
    Solicitante NVARCHAR(200) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Recebida'
        CHECK (Status IN ('Recebida', 'EmAnalise', 'EmAtendimento', 'Concluida', 'Cancelada')),
    CriadaEm DATETIME2 NOT NULL DEFAULT SYSDATETIME(),
    AtualizadaEm DATETIME2 NULL
);
GO

-- Exemplos (os mesmos que a API carrega na primeira execução)
INSERT INTO Solicitacoes (Titulo, Descricao, Categoria, Solicitante, Status, CriadaEm)
VALUES
    (N'Buraco na Rua das Flores', N'Buraco grande no asfalto em frente ao nº 120, risco para carros e pedestres.', N'Infraestrutura', N'Maria da Silva', 'EmAtendimento', DATEADD(DAY, -5, SYSDATETIME())),
    (N'Lâmpada queimada na Praça Central', N'Poste apagado há uma semana na praça, local ficou escuro à noite.', N'Iluminação pública', N'João Pereira', 'Recebida', DATEADD(DAY, -1, SYSDATETIME())),
    (N'Poda de árvore na Av. Principal', N'Galhos encostando na fiação elétrica, risco de queda e curto-circuito.', N'Meio ambiente', N'Ana Souza', 'Concluida', DATEADD(DAY, -12, SYSDATETIME()));
GO

-- ------------------------------------------------------------
-- Consultas úteis (equivalentes aos endpoints da API)
-- ------------------------------------------------------------

-- Listar todas as solicitações, da mais recente para a mais antiga
SELECT Id, Titulo, Categoria, Solicitante, Status, CriadaEm
FROM Solicitacoes
ORDER BY CriadaEm DESC;
GO

-- Filtrar por status (equivale a GET /api/solicitacoes?status=Recebida)
SELECT Id, Titulo, Categoria, Solicitante, CriadaEm
FROM Solicitacoes
WHERE Status = 'Recebida'
ORDER BY CriadaEm DESC;
GO

-- Resumo por status — relatório simples (equivale a GET /api/solicitacoes/resumo)
SELECT Status, COUNT(*) AS Quantidade
FROM Solicitacoes
GROUP BY Status
ORDER BY Quantidade DESC;
GO

-- Buscar por categoria
SELECT Id, Titulo, Solicitante, Status
FROM Solicitacoes
WHERE Categoria LIKE '%Infraestrutura%';
GO

-- Atualizar o status de uma solicitação (equivale a PUT /api/solicitacoes/{id}/status)
UPDATE Solicitacoes
SET Status = 'EmAtendimento', AtualizadaEm = SYSDATETIME()
WHERE Id = 2;
GO

-- Editar os dados de uma solicitação (equivale a PUT /api/solicitacoes/{id})
UPDATE Solicitacoes
SET Titulo = 'Coleta de lixo atrasada',
    Descricao = 'Lixo acumulado há 4 dias, com mau cheiro.',
    Categoria = 'Limpeza urbana',
    Solicitante = 'Carlos Lima Silva',
    AtualizadaEm = SYSDATETIME()
WHERE Id = 2;
GO

-- Listar com paginação (equivale a GET /api/solicitacoes?pagina=2&limite=10)
SELECT Id, Titulo, Categoria, Solicitante, Status, CriadaEm
FROM Solicitacoes
ORDER BY CriadaEm DESC
OFFSET 10 ROWS FETCH NEXT 10 ROWS ONLY;
GO
