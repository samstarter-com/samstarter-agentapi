## Overview

> **Obsolete for new deployments.** This ASP.NET Agent API is retained for existing installations and rollback only. New Agent API development is in the separate `samstarter-agentapi-go` project; verify feature parity before migrating an existing deployment.

This is a code base of agent https://samstarter.com

## Local Development

The Development settings connect this Agent API to the shared `SamStarter` database on `localhost\MSSQLSERVER01` using Windows integrated authentication. The local launch profile listens on `http://localhost:8081`.

Run the API from this solution folder:

```powershell
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet run --project src/SWI.SoftStock.AgentWebApi.IIS2/SWI.SoftStock.AgentWebApi.IIS2.csproj -- --urls http://localhost:8081
```

Swagger is available at `http://localhost:8081/swagger`. The read-only connectivity check is `GET /agent/api/companies/check/{uniqueCompanyId}`.