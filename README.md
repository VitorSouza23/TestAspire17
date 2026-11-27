# TestAspire17

A .NET Aspire sample distributed application. The AppHost starts a sample ASP.NET
Core Web API together with PostgreSQL and Redis. The API initializes its
`customers` table on startup, provides endpoints to list, retrieve, and create
customers, and uses
Redis-backed hybrid caching when retrieving a customer by ID.

## Prerequisites

- .NET 11 SDK
- Aspire CLI
- Docker, Podman or WSL Containers (or another Docker-compatible container runtime) running

Install the Aspire CLI as a global .NET tool if it is not already installed:

```powershell
dotnet tool install -g Aspire.Cli
```

## Run locally

From the repository root, restore the projects and start the Aspire AppHost:

```powershell
dotnet restore
aspire start
```

Aspire starts the API, PostgreSQL, and Redis. Open the Aspire dashboard URL
printed by the CLI to inspect resources and find the API endpoint. The API's
Scalar documentation is available at `/scalar` in Development.

Stop the AppHost when finished:

```powershell
aspire stop
```

## API endpoints

- `GET /customers` - list customers
- `GET /customers/{id}` - retrieve a customer (cached)
- `POST /customers` - create a customer

Example request:

```powershell
Invoke-RestMethod -Uri "<api-base-url>/customers" `
  -Method Post `
  -ContentType "application/json" `
  -Body '{"name":"Ada Lovelace"}'
```
