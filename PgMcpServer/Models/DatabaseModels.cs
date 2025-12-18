namespace PgMcpServer.Models;

/// <summary>
/// Representa um schema do PostgreSQL
/// </summary>
public class SchemaInfo
{
    public string Name { get; set; } = string.Empty;
    public string Owner { get; set; } = string.Empty;
    public DateTime? CreatedAt { get; set; }
    public string? Description { get; set; }
}

/// <summary>
/// Representa uma tabela do PostgreSQL
/// </summary>
public class TableInfo
{
    public string Schema { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Owner { get; set; } = string.Empty;
    public int RowCount { get; set; }
    public DateTime? CreatedAt { get; set; }
    public string? Description { get; set; }
}

/// <summary>
/// Representa uma coluna de uma tabela
/// </summary>
public class ColumnInfo
{
    public string Name { get; set; } = string.Empty;
    public string DataType { get; set; } = string.Empty;
    public bool IsNullable { get; set; }
    public int? CharacterMaxLength { get; set; }
    public int? NumericPrecision { get; set; }
    public int? NumericScale { get; set; }
    public string? DefaultValue { get; set; }
    public bool IsPrimaryKey { get; set; }

}

/// <summary>
/// Representa uma função ou procedure do PostgreSQL
/// </summary>
public class FunctionInfo
{
    public string Schema { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ReturnType { get; set; } = string.Empty;
    public string? Parameters { get; set; }
    public string? Description { get; set; }
    public bool IsProcedure { get; set; }
    public string? SourceCode { get; set; }
}

/// <summary>
/// Resultado da execução de uma query
/// </summary>
public class QueryResult
{
    public List<Dictionary<string, object?>> Rows { get; set; } = [];
    public int RowCount { get; set; }
    public List<string> Columns { get; set; } = [];
    public string? Error { get; set; }
    public long ExecutionTimeMs { get; set; }
    public bool Success => Error == null;
}

/// <summary>
/// Informações de conexão com o banco de dados
/// </summary>
public class ConnectionInfo
{
    public bool IsConnected { get; set; }
    public string? Server { get; set; }
    public string? Database { get; set; }
    public string? Version { get; set; }
    public string? Error { get; set; }
}