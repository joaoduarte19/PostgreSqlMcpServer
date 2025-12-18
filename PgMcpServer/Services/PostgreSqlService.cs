using Microsoft.Extensions.Logging;
using Npgsql;
using PgMcpServer.Models;
using System.Diagnostics;

namespace PgMcpServer.Services;

/// <summary>
/// Implementação do serviço de análise de PostgreSQL
/// </summary>
public class PostgreSqlService(NpgsqlDataSource dataSource, ILogger<PostgreSqlService> logger) : IDatabaseService
{
    private NpgsqlConnection CreateConnection()
    {
        return dataSource.CreateConnection();
    }

    public async Task<ConnectionInfo> TestConnectionAsync()
    {
        try
        {
            using var conn = CreateConnection();
            await conn.OpenAsync();

            var version = conn.PostgreSqlVersion;
            var database = conn.Database;
            var server = conn.Host;

            await conn.CloseAsync();

            logger.LogInformation("Conexão com PostgreSQL bem-sucedida: {Server}/{Database}", server, database);

            return new ConnectionInfo
            {
                IsConnected = true,
                Server = server,
                Database = database,
                Version = $"{version.Major}.{version.Minor}. {version.Build}"
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao testar conexão com o banco de dados");
            return new ConnectionInfo
            {
                IsConnected = false,
                Error = ex.Message
            };
        }
    }

    public async Task<List<SchemaInfo>> GetSchemasAsync()
    {
        var schemas = new List<SchemaInfo>();

        try
        {
            using var conn = CreateConnection();
            await conn.OpenAsync();

            const string query = @"
                SELECT 
                    n.nspname as name,
                    pg_catalog.pg_get_userbyid(n.nspowner) as owner,
                    d.description
                FROM pg_catalog.pg_namespace n
                LEFT JOIN pg_catalog.pg_description d ON d.objoid = n.oid AND d.objsubid = 0
                WHERE n.nspname NOT IN ('pg_catalog', 'information_schema', 'pg_toast', 'pg_temp_1')
                ORDER BY n.nspname;
            ";

            using var cmd = new NpgsqlCommand(query, conn);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                schemas.Add(new SchemaInfo
                {
                    Name = reader.GetString(0),
                    Owner = reader.GetString(1),
                    Description = reader.IsDBNull(2) ? null : reader.GetString(2)
                });
            }

            logger.LogInformation("Recuperados {Count} schemas", schemas.Count);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao obter schemas");
            throw;
        }

        return schemas;
    }

    public async Task<List<TableInfo>> GetTablesAsync(string schemaName)
    {
        var tables = new List<TableInfo>();

        try
        {
            using var conn = CreateConnection();
            await conn.OpenAsync();

            const string query = @"
                SELECT 
                    t. table_schema,
                    t.table_name,
                    pg_catalog.pg_get_userbyid(c.relowner) as owner,
                    COALESCE((SELECT n_live_tup FROM pg_stat_user_tables 
                        WHERE schemaname = t.table_schema AND relname = t.table_name), 0) as row_count,
                    d.description
                FROM information_schema.tables t
                JOIN pg_catalog.pg_class c ON c.relname = t.table_name
                JOIN pg_catalog.pg_namespace n ON n.oid = c.relnamespace AND n.nspname = t. table_schema
                LEFT JOIN pg_catalog.pg_description d ON d.objoid = c.oid AND d.objsubid = 0
                WHERE t.table_schema = @schema_name
                  AND t.table_type = 'BASE TABLE'
                ORDER BY t.table_name;
            ";

            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@schema_name", schemaName);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                tables.Add(new TableInfo
                {
                    Schema = reader.GetString(0),
                    Name = reader.GetString(1),
                    Owner = reader.GetString(2),
                    RowCount = reader.GetInt32(3),
                    Description = reader.IsDBNull(4) ? null : reader.GetString(4)
                });
            }

            logger.LogInformation("Recuperadas {Count} tabelas do schema '{Schema}'", tables.Count, schemaName);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao obter tabelas do schema '{Schema}'", schemaName);
            throw;
        }

        return tables;
    }

    public async Task<List<ColumnInfo>> GetColumnsAsync(string schemaName, string tableName)
    {
        var columns = new List<ColumnInfo>();

        try
        {
            using var conn = CreateConnection();
            await conn.OpenAsync();

            const string query = @"
                SELECT 
                 c.column_name,
                 c.data_type,
                 CASE WHEN c.is_nullable = 'YES' THEN true ELSE false END as is_nullable,
                 c.character_maximum_length,
                 c.numeric_precision,
                 c.numeric_scale,
                 c.column_default,
                 cc.column_name IS NOT NULL AS is_primary_key
                FROM information_schema.COLUMNS c
                  LEFT JOIN information_schema.table_constraints tc ON tc.table_schema = c.table_schema
                                                                   AND tc.table_name = c.table_name
                                                                   AND tc.constraint_type = 'PRIMARY KEY'
                  LEFT JOIN information_schema.constraint_column_usage cc ON cc.table_schema = c.table_schema
                                                                         AND cc.table_name = c.table_name
                                                                         AND cc.constraint_name = tc.constraint_name
                                                                         AND cc.column_name = c.column_name
                WHERE c.table_schema = @schema_name
                  AND c.table_name = @table_name
            ";

            using var cmd = new NpgsqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@schema_name", schemaName);
            cmd.Parameters.AddWithValue("@table_name", tableName);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                columns.Add(new ColumnInfo
                {
                    Name = reader.GetString(0),
                    DataType = reader.GetString(1),
                    IsNullable = reader.GetBoolean(2),
                    CharacterMaxLength = reader.IsDBNull(3) ? null : reader.GetInt32(3),
                    NumericPrecision = reader.IsDBNull(4) ? null : reader.GetInt32(4),
                    NumericScale = reader.IsDBNull(5) ? null : reader.GetInt32(5),
                    DefaultValue = reader.IsDBNull(4) ? null : reader.GetString(6),
                    IsPrimaryKey = reader.GetBoolean(7)
                });
            }

            logger.LogInformation("Recuperadas {Count} colunas da tabela '{Schema}.{Table}'", columns.Count, schemaName, tableName);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao obter colunas da tabela '{Schema}.{Table}'", schemaName, tableName);
            throw;
        }

        return columns;
    }

    public async Task<List<FunctionInfo>> GetFunctionsAsync(string? schemaName = null)
    {
        var functions = new List<FunctionInfo>();

        try
        {
            using var conn = CreateConnection();
            await conn.OpenAsync();

            var query = @"
                SELECT 
                    n.nspname as schema,
                    p.proname as name,
                    pg_catalog.format_type(p.prorettype, NULL) as return_type,
                    pg_catalog.pg_get_function_identity_arguments(p. oid) as parameters,
                    d.description,
                    CASE WHEN p.prokind = 'p' THEN true ELSE false END as is_procedure,
                    pg_get_functiondef(p.oid) as source_code
                FROM pg_catalog.pg_proc p
                JOIN pg_catalog. pg_namespace n ON n.oid = p.pronamespace
                LEFT JOIN pg_catalog.pg_description d ON d.objoid = p. oid AND d.objsubid = 0
                WHERE n.nspname NOT IN ('pg_catalog', 'information_schema', 'pg_toast')
            ";

            if (!string.IsNullOrWhiteSpace(schemaName))
            {
                query += " AND n.nspname = @schema_name";
            }

            query += " ORDER BY n.nspname, p.proname;";

            using var cmd = new NpgsqlCommand(query, conn);
            if (!string.IsNullOrWhiteSpace(schemaName))
            {
                cmd.Parameters.AddWithValue("@schema_name", schemaName);
            }

            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                functions.Add(new FunctionInfo
                {
                    Schema = reader.GetString(0),
                    Name = reader.GetString(1),
                    ReturnType = reader.GetString(2),
                    Parameters = reader.IsDBNull(3) ? null : reader.GetString(3),
                    Description = reader.IsDBNull(4) ? null : reader.GetString(4),
                    IsProcedure = reader.GetBoolean(5),
                    SourceCode = reader.IsDBNull(6) ? null : reader.GetString(6)
                });
            }

            logger.LogInformation("Recuperadas {Count} functions/procedures", functions.Count);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao obter functions/procedures");
            throw;
        }

        return functions;
    }

    public async Task<QueryResult> ExecuteQueryAsync(string query)
    {
        var result = new QueryResult();
        var stopwatch = Stopwatch.StartNew();

        try
        {
            using var conn = CreateConnection();
            await conn.OpenAsync();

            using var cmd = new NpgsqlCommand(query, conn);
            cmd.CommandTimeout = 300; // 5 minutos

            using var reader = await cmd.ExecuteReaderAsync();

            // Pegar nomes das colunas
            for (int i = 0; i < reader.FieldCount; i++)
            {
                result.Columns.Add(reader.GetName(i));
            }

            // Pegar dados
            while (await reader.ReadAsync())
            {
                var row = new Dictionary<string, object?>();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    row[result.Columns[i]] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                }
                result.Rows.Add(row);
            }

            result.RowCount = result.Rows.Count;
            logger.LogInformation("Query executada com sucesso em {ElapsedMs}ms.  Retornou {RowCount} linhas",
                stopwatch.ElapsedMilliseconds, result.RowCount);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao executar query");
            result.Error = ex.Message;
        }
        finally
        {
            stopwatch.Stop();
            result.ExecutionTimeMs = stopwatch.ElapsedMilliseconds;
        }

        return result;
    }

    public async Task<int> ExecuteCommandAsync(string command)
    {
        try
        {
            using var conn = CreateConnection();
            await conn.OpenAsync();
            using var cmd = new NpgsqlCommand(command, conn);
            cmd.CommandTimeout = 300; // 5 minutos
            var affectedRows = await cmd.ExecuteNonQueryAsync();
            logger.LogInformation("Comando executado com sucesso. Linhas afetadas: {AffectedRows}", affectedRows);
            return affectedRows;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao executar comando");
            throw;
        }
    }

    public async Task<QueryResult> ValidateQueryAsync(string query)
    {
        var result = new QueryResult();

        try
        {
            using var conn = CreateConnection();
            await conn.OpenAsync();

            const string validationQuery = "EXPLAIN (FORMAT json) ";
            using var cmd = new NpgsqlCommand(validationQuery + query, conn);
            cmd.CommandTimeout = 30;

            await cmd.ExecuteScalarAsync();
            logger.LogInformation("Query validada com sucesso");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro na validação da query");
            result.Error = $"Erro de sintaxe: {ex.Message}";
        }

        return result;
    }
}
