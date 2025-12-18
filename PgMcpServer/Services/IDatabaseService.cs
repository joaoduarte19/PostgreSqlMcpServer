using PgMcpServer.Models;

namespace PgMcpServer.Services;

/// <summary>
/// Interface para serviço de análise de banco de dados PostgreSQL
/// </summary>
public interface IDatabaseService
{
    /// <summary>
    /// Testa a conexão com o banco de dados
    /// </summary>
    Task<ConnectionInfo> TestConnectionAsync();

    /// <summary>
    /// Obtém todos os schemas do banco de dados
    /// </summary>
    Task<List<SchemaInfo>> GetSchemasAsync();

    /// <summary>
    /// Obtém todas as tabelas de um schema específico
    /// </summary>
    Task<List<TableInfo>> GetTablesAsync(string schemaName);

    /// <summary>
    /// Obtém todas as colunas de uma tabela com seus metadados
    /// </summary>
    Task<List<ColumnInfo>> GetColumnsAsync(string schemaName, string tableName);

    /// <summary>
    /// Obtém todas as functions e procedures do banco
    /// </summary>
    Task<List<FunctionInfo>> GetFunctionsAsync(string? schemaName = null);

    /// <summary>
    /// Executa uma query SQL e retorna os resultados
    /// </summary>
    Task<QueryResult> ExecuteQueryAsync(string query);

    /// <summary>
    /// Executa um comando SQL que não retorna resultados (INSERT, UPDATE, DELETE, etc.)
    /// </summary>
    Task<int> ExecuteCommandAsync(string command);

    /// <summary>
    /// Valida a sintaxe de uma query SQL
    /// </summary>
    Task<QueryResult> ValidateQueryAsync(string query);
}