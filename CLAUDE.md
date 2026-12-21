# QubeFin Backend – instructions for Claude

.NET 10 microservices (ASP.NET minimal APIs, Clean Architecture, MediatR, FluentValidation, FluentResults, EF Core on one shared SQL Server database).

## NEVER read credentials or configuration secrets (always applies)

- Do **not** open, read, cat, grep, search, diff, summarize or print any of these, with any tool (Read, Grep, Bash, PowerShell, git diff/show/log -p):
  - `appsettings.json`, `appsettings.*.json` (every service and the Gateway)
  - `.env`, `.env.*`, `secrets.json`, `*.pfx`, `*.pubxml.user`, `*.user`, key/token/certificate files
  - anything else that may hold a connection string, JWT signing secret, API key, password or token
- If a value from one of these files is needed, **ask the user** for it, or tell the user which key to set. Never copy these files to create new ones; create new config files with empty placeholders only.
- Do not paste credentials into code, docs, commit messages or external services. If one is seen by accident, do not repeat it; tell the user.
- These files are git-ignored per service (`.gitignore`). When adding a new service, add its `appsettings.json` path to `.gitignore` in the same change. Do not stage or commit config files.
- `git diff`/`git status --short` are fine, but exclude config files (`-- ':!**/appsettings*.json'`) when showing diffs.

## Solution layout

```
Gateway/                 YARP gateway
Host/                    AppHost (Aspire) + ServiceDefaults
Microservices/<Name>/    QubeFin.<Name>.Api | .Application | .Infrastructure | .Persistence
Shared/QubeFin.Core      Endpoint base, Result/Error types, identity helpers, OpenAPI
Shared/QubeFin.Persistence  Scaffolded entities (Entities/), QubeFinDataContext, domain Models/<Area>, Mappers/<Area>
```

Dependency direction: `Api -> Application -> Persistence -> Shared`. `Api` also references `Infrastructure`.
A new microservice is copied from an existing one (Global/Finance) and registered in `qubefin.slnx`, `Host/QubeFin.AppHost` (AppHost.cs + csproj), the Gateway Swagger list, and `.gitignore`.

## Code conventions (follow existing code)

- One use case per file under `Application/<Feature>/Commands|Queries/`, with `#region` blocks: COMMAND/QUERY, VALIDATION, HANDLER. Models/requests in `Application/<Feature>/Models/`.
- Endpoints: one class per feature in `Api/Endpoints`, implementing `IEndpoint`, every route `.RequireAuthorization()`, with `WithSummary` and `WithTags`. Results go through `result.ToHttpResult()`.
- **`QubeFinDataContext` is used only inside repository classes** (`Persistence/Repositories`). Handlers depend on repository interfaces and `IUnitOfWork` (for `SaveChangesAsync`) – never on the DbContext. Register repositories in the service's `Persistence/DependencyInjection.cs`.
- Errors: `RecordNotFoundError` (404), `ValidationError` (400), `UnauthorizedError`, `ForbiddenError`.
- Current user: `principal.Identity.GetUserId()` from `QubeFin.Core.Identity`.
- Search endpoints are `POST <resource>/search` taking a `SearchParam` subclass (`SearchText, SortOn, SortDirection, PageIndex, PageSize`) and returning `{ results, totalRecords }`.
- Do not edit scaffolded files in `Shared/QubeFin.Persistence/Entities` by hand.

## Documentation

After any change to a service's behaviour, update that service's `README.md` in the same turn (`Microservices/Loan/README.md`, `Microservices/Finance/README.md`).

## Build

```powershell
dotnet build Microservices/<Name>/QubeFin.<Name>.Api
dotnet build Host/QubeFin.AppHost
```
