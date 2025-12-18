# MCP Server

This README was created using the C# MCP server project template.
It demonstrates how you can easily create an MCP server using C# and publish it as a NuGet package.

The MCP server is built as a self-contained application and does not require the .NET runtime to be installed on the target machine.
However, since it is self-contained, it must be built for each target platform separately.
By default, the template is configured to build for:
* `win-x64`
* `win-arm64`
* `osx-arm64`
* `linux-x64`
* `linux-arm64`
* `linux-musl-x64`

If your users require more platforms to be supported, update the list of runtime identifiers in the project's `<RuntimeIdentifiers />` element.

See [aka.ms/nuget/mcp/guide](https://aka.ms/nuget/mcp/guide) for the full guide.

Please note that this template is currently in an early preview stage. If you have feedback, please take a [brief survey](http://aka.ms/dotnet-mcp-template-survey).

## Developing locally

To test this MCP server from source code (locally) without using a built MCP server package, you can configure your IDE to run the project directly using `dotnet run`.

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

## Build and publish docker

To build and publish the MCP server as a Docker image, you can use the provided `Dockerfile` in the project. Here are the steps to build and push the Docker image:
1. Build the Docker image:
   ```bash
   docker build -t registry.jrsistemas.net/dotnet/tools/pg-mcp-server .
   ```

2. Tag the Docker image with the appropriate version:
   ```bash
   docker tag registry.jrsistemas.net/dotnet/tools/pg-mcp-server registry.jrsistemas.net/dotnet/tools/pg-mcp-server:<version>
   ```

3. Push the Docker image to the registry:
   ```bash
   docker push registry.jrsistemas.net/dotnet/tools/pg-mcp-server:<version>
   ```
 

## Using with docker

Docker requires some additional configuration to allow the MCP server to connect to a PostgreSQL database running on the host machine.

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
        "PG_CONNECTION_STRING=Host=host.docker.internal;Port=5432;Database=seu_banco;Username=postgres;Password=postgres;SearchPath=public;",
        "registry.jrsistemas.net/dotnet/tools/pg-mcp-server:latest"
      ]
    }
  }
}
```
