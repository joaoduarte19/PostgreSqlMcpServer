# PostgreSQL MCP Server

Um servidor Model Context Protocol (MCP) para interação com bancos de dados PostgreSQL, fornecendo ferramentas para exploração de esquemas, execução de queries e gerenciamento de dados.

## 🔧 Funcionalidades

Este servidor MCP expõe 8 ferramentas para interagir com bancos de dados PostgreSQL:

### Exploração de Estruturas

- **ListSchemasAsync**: Lista todos os schemas do banco de dados PostgreSQL
- **ListTablesAsync**: Lista todas as tabelas de um schema específico
- **GetTableColumnsAsync**: Obtém metadados completos das colunas de uma tabela (nome, tipo, nullable, tamanho, precisão, valor padrão, chave primária)
- **ListFunctionAsync**: Lista funções e procedures de um schema, incluindo tipo de retorno, parâmetros e código-fonte

### Execução de SQL

- **ExecuteQueryAsync**: Executa queries SQL (SELECT) e retorna resultados com tempo de execução
- **ExecuteCommandAsync**: Executa comandos SQL (INSERT, UPDATE, DELETE) e retorna o número de linhas afetadas
- **ValidateQueryAsync**: Valida a sintaxe de uma query SQL sem executá-la

### Diagnóstico

- **TestConnectionAsync**: Testa a conexão com o banco de dados e retorna informações do servidor, database e versão do PostgreSQL

## 💡 Casos de Uso

- Explorar estruturas de bancos de dados PostgreSQL
- Executar queries e comandos SQL de forma programática
- Analisar schemas, tabelas, funções e procedures
- Validar queries antes da execução
- Integrar assistentes de IA com bancos de dados PostgreSQL

## Developing locally

## Desenvolvimento local

Para testar este servidor MCP a partir do código-fonte (localmente) sem usar um pacote de servidor MCP compilado, você pode configurar sua IDE para executar o projeto diretamente usando `dotnet run`.

```json
{
  "servers": {
    "PgMcpServer": {
      "type": "stdio",
      "command": "dotnet",
      "args": [
        "run",
        "--project",
        "<PATH TO PROJECT DIRECTORY>"
      ],
	    "env": {
	      "PG_CONNECTION_STRING": "Host=localhost;Port=5432;Database=seu_banco;Username=usuario;Password=senha"
	    }
    }
  }
}
```

## Compilar e publicar docker

Para compilar e publicar o servidor MCP como uma imagem Docker, você pode usar o `Dockerfile` fornecido no projeto. Aqui estão os passos para compilar e enviar a imagem Docker:


1. Build the Docker image:
  ```bash
  docker build -t <seu-docker-registry>/pg-mcp-server .
  ```

2. Marque a imagem Docker com a versão apropriada:
  ```bash
  docker tag <seu-docker-registry>/pg-mcp-server <seu-docker-registry>/pg-mcp-server:<version>
  ```

3. Envie a imagem Docker para o registro:
  ```bash
  docker push <seu-docker-registry>/pg-mcp-server:<version>
  ```

## Usando com Docker

O Docker requer algumas configurações adicionais para permitir que o servidor MCP se conecte a um banco de dados PostgreSQL em execução na máquina host.


```json
{
  "servers": {
    "PgMcpServer": {
      "command": "docker",
      "args": [
        "run",
        "--rm",
        "-i",
        "--add-host=host.docker.internal:host-gateway",
        "-e",
        "PG_CONNECTION_STRING=Host=host.docker.internal;Port=5432;Database=seu_banco;Username=postgres;Password=postgres;",
        "<seu-docker-registry>/pg-mcp-server:<version>"
      ]
    }
  }
}
```
