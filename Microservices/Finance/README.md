# QubeFin Finance Service (backend)

The Finance microservice manages accounting master data: **account groups** (Tbl_AccountGroup) and
**account ledgers** (Tbl_AccountLedger, read only for now). ASP.NET minimal API, Clean Architecture,
MediatR, FluentValidation and EF Core. It is structured like the Global and Loan services.

---

## 1. Solution layout

```
Microservices/Finance
├── QubeFin.Finance.Api             Program.cs and endpoint classes
├── QubeFin.Finance.Application     Commands, queries, validators, request models
├── QubeFin.Finance.Persistence     Repositories and EF Core registration (all DbContext access)
└── QubeFin.Finance.Infrastructure  JWT authentication and CORS setup
Shared/QubeFin.Persistence          Entities, QubeFinDataContext, Models/Finance, Mappers/Finance
```

Dependency direction: `Api -> Application -> Persistence -> Shared`. Target framework: .NET 10.

Local URLs: `http://localhost:5251`, `https://localhost:7251` (Scalar UI at `/scalar/v1`).
Registered in `qubefin.slnx`, the AppHost (`qubefin-finance-api`) and the gateway Swagger list (`finance-api`).

## 2. Configuration

`QubeFin.Finance.Api/appsettings.json` is git-ignored and is not committed. Set:

| Key | Purpose |
| --- | --- |
| `ConnectionStrings:DataConnection` | SQL Server connection (shared QubeFin database) |
| `JwtSettings:Issuer`, `JwtSettings:SigningSecret` | Must match the Auth service so tokens validate |

The gateway also needs a `finance-api` route and cluster pointing to port 5251.

## 3. Request pipeline

1. An endpoint class (`IEndpoint`) receives the request; every route requires a JWT (`RequireAuthorization`).
2. It sends a MediatR command or query. `ValidationBehavior` runs the validator first (failures return HTTP 400).
3. The handler applies business rules through a **repository** and saves with `IUnitOfWork`.
   `QubeFinDataContext` is only used inside repository classes.
4. `Result<T>.ToHttpResult()` maps the outcome: value -> 200, `ValidationError` -> 400,
   `RecordNotFoundError` -> 404, `UnauthorizedError` -> 401, `ForbiddenError` -> 403, other -> 500.

Each use case is one file with `COMMAND/QUERY`, `VALIDATION` and `HANDLER` regions.

## 4. API reference

All routes need `Authorization: Bearer <token>`.

### Account Group (`Tbl_AccountGroup`)

| Method | Route | Description |
| --- | --- | --- |
| GET | `/account-groups` | All groups, ordered by code sequence |
| GET | `/account-groups/{id}` | One group (404 if missing) |
| POST | `/account-groups/search` | Paged search |
| POST | `/account-groups` | Create |
| PUT | `/account-groups` | Update |
| DELETE | `/account-groups/{id}` | Delete |

Response item: `id, name, codeSequence, code, accHeadId, accHeadName, parentId, parentName, isSystemDefined`.

Create / update body (`id` is used by update only):

```json
{ "id": "guid", "name": "Current Assets", "code": "CA", "accHeadId": "guid", "parentId": null }
```

Search body:

```json
{ "searchText": "asset", "sortOn": "name", "sortDirection": "ASC", "pageIndex": 0, "pageSize": 10,
  "accHeadId": null, "parentId": null }
```

Returns `{ "results": [...], "totalRecords": 0 }`. `searchText` matches name, code or account head name.
`sortOn`: `name`, `code`, `accHeadName`; default is code sequence. `pageSize` 0 returns all rows.

Business rules:
- `name` required (max 50); `code` required (max 10) and unique.
- `accHeadId` must exist; `parentId`, if given, must exist and cannot be the group itself.
- `codeSequence` is assigned by the server (current max + 1).
- System defined groups (`isSystemDefined`) cannot be updated or deleted.
- Delete is blocked while the group has child groups or ledgers.

### Account Ledger (`Tbl_AccountLedger`, read only)

| Method | Route | Description |
| --- | --- | --- |
| GET | `/account-ledgers?searchText=&accGroupId=&limit=` | Ledgers ordered by code sequence. All filters are optional: `searchText` matches description, code or alias; `accGroupId` limits to one account group; `limit` caps the rows (use it for searchable dropdowns). With no filters every ledger is returned |
| GET | `/account-ledgers/{id}` | One ledger (404 if missing) |

Full item (list / by id): `id, codeSequence, code, description, alias, accGroupId, openingBalance, openingDate, isSystemDefined, createdBy, createdOn, lastModifiedBy, lastModifiedOn`.

## 5. Where things live

| Concern | Location |
| --- | --- |
| Endpoints | `QubeFin.Finance.Api/Endpoints/AccountGroupEndpoints.cs`, `AccountLedgerEndpoints.cs` |
| Use cases | `QubeFin.Finance.Application/AccountGroups/{Commands,Queries,Models}`, `AccountLedgers/Queries` |
| Repositories | `QubeFin.Finance.Persistence/Repositories/AccountGroupRepository.cs`, `AccountLedgerRepository.cs` |
| Domain models and mappers | `Shared/QubeFin.Persistence/Models/Finance`, `Mappers/Finance` |

## 6. Adding a feature

1. Add a domain model, response and mapper under `Shared/QubeFin.Persistence/.../Finance` if needed.
2. Add a repository interface and class (all DbContext code) and register it in `Persistence/DependencyInjection.cs`.
3. Add commands/queries under `Application/<Feature>/` (COMMAND, VALIDATION, HANDLER regions).
4. Add an `IEndpoint` class in `Api/Endpoints`.
5. Build (`dotnet build Microservices/Finance/QubeFin.Finance.Api`) and update this README.

## 7. Not implemented yet

Create/update/delete for account ledgers, account heads, vouchers and reports.

## 7. Test data

`Scripts/seed-dummy-account-ledgers.sql` inserts a small dummy chart of accounts for testing the Loan product Ledger Mapping dropdowns:
account heads (Assets, Liabilities, Income, Expenses, only if missing), 5 groups (codes `DUM-xx`) and 16 ledgers (codes `DUM-xxxx`).
It is safe to run twice and ends with `DELETE` lines to remove the groups and ledgers. Run it in SSMS against a test database only.
