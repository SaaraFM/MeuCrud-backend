# MeuCrud API

API REST para gerenciamento de produtos.

## Stack

- ASP.NET Core 8
- Entity Framework Core 8
- PostgreSQL (Npgsql)
- Swagger (OpenAPI)

## Endpoints principais

Base: /api/produtos

- GET /api/produtos
- GET /api/produtos/{id}
- POST /api/produtos
- PUT /api/produtos/{id}
- DELETE /api/produtos/{id}

## Requisitos

- .NET SDK 8
- PostgreSQL ativo

## Configuracao

Edite [MeuCrud.Api/appsettings.json](appsettings.json) e configure a connection string em ConnectionStrings:DefaultConnection.

## Execucao

```bash
dotnet run --project MeuCrud.Api.csproj
```

Swagger: /swagger

## Migrations

Criar migration:

```bash
dotnet ef migrations add NomeDaMigration
```

Aplicar no banco:

```bash
dotnet ef database update
```
