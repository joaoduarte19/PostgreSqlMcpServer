using ModelContextProtocol.Server;
using PgMcpServer.Models;
using PgMcpServer.Services;
using System.ComponentModel;

namespace PgMcpServer.Tools;

internal class PostgreSqlTools(IDatabaseService databaseService)
{
    [McpServerTool]
    [Description("Lista todos os schemas do banco de dados PostgreSql.")]
    public async Task<List<string>> ListSchemasAsync()
    {
        var schemas = await databaseService.GetSchemasAsync();
        return schemas.ConvertAll(s => s.Name);
    }

    [McpServerTool]
    [Description("Lista todas as tabelas de um schema específico.")]
    public async Task<List<string>> ListTablesAsync(
        [Description("Nome do schema.")] string schemaName)
    {
        var tables = await databaseService.GetTablesAsync(schemaName);
        return tables.ConvertAll(t => t.Name);
    }

    [McpServerTool]
    [Description("Obtém os metadados das colunas de uma tabela específica.")]
    public async Task<List<ColumnInfo>> GetTableColumnsAsync(
        [Description("Nome do schema.")] string schemaName,
        [Description("Nome da tabela.")] string tableName)
    {
        return await databaseService.GetColumnsAsync(schemaName, tableName);
    }

    [McpServerTool]
    [Description("Lista as funções e procedures de um schema.")]
    public async Task<List<FunctionInfo>> ListFunctionAsync(
        [Description("Nome do schema.")] string schemaName)
    {
        return await databaseService.GetFunctionsAsync(schemaName);
    }

    [McpServerTool]
    [Description("Executa uma query SQL e retorna os resultados.")]
    public async Task<QueryResult> ExecuteQueryAsync(
        [Description("Query SQL a ser executada.")] string query)
    {
        return await databaseService.ExecuteQueryAsync(query);
    }

    [McpServerTool]
    [Description("Executa um comando SQL (INSERT, UPDATE, DELETE) e retorna o número de linhas afetadas.")]
    public async Task<int> ExecuteCommandAsync(
        [Description("Comando SQL a ser executado.")] string command)
    {
        return await databaseService.ExecuteCommandAsync(command);
    }

    [McpServerTool]
    [Description("Valida a sintaxe de uma query SQL.")]
    public async Task<QueryResult> ValidateQueryAsync(
        [Description("Query SQL a ser validada.")] string query)
    {
        return await databaseService.ValidateQueryAsync(query);
    }

    [McpServerTool]
    [Description("Testa a conexão com o banco de dados PostgreSql.")]
    public async Task<ConnectionInfo> TestConnectionAsync()
    {
        return await databaseService.TestConnectionAsync();
    }


}
