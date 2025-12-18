using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Npgsql;
using PgMcpServer.Services;
using PgMcpServer.Tools;

var builder = Host.CreateApplicationBuilder(args);

// Configure all logs to go to stderr (stdout is used for the MCP protocol messages).
builder.Logging.AddConsole(o => o.LogToStandardErrorThreshold = LogLevel.Trace);

var connString = Environment.GetEnvironmentVariable("PG_CONNECTION_STRING") ?? throw new Exception("Environment variable \"PG_CONNECTION_STRING\" not found.");

var dataSourceBuilder = new NpgsqlDataSourceBuilder(connString);
builder.Services.AddSingleton<NpgsqlDataSource>(dataSourceBuilder.Build());

builder.Services.AddSingleton<IDatabaseService, PostgreSqlService>();
builder.Services.AddSingleton<PostgreSqlService>();
// Add the MCP services: the transport to use (stdio) and the tools to register.
builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithTools<PostgreSqlTools>();

await builder.Build().RunAsync();
