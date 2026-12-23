# QubeFin Loan Service (backend)

The Loan microservice manages **loan products** and their **approval workflow**: the product's basic
details, which application steps it uses, and which roles (posts) approve it, level by level.
It is an ASP.NET minimal-API service built with Clean Architecture, MediatR and EF Core.

> Scope today: loan product master data and the approval workflow. Loan applications, disbursement and
> collection are not part of this service yet (their tables exist in the shared database).

---

## 1. Solution layout

```
Microservices/Loan
├── QubeFin.Loan.Api             HTTP layer: Program.cs and the endpoint classes
├── QubeFin.Loan.Application     Use cases: commands, queries, validators, models
├── QubeFin.Loan.Persistence     Repositories and EF Core registration
└── QubeFin.Loan.Infrastructure  JWT authentication setup
Shared/QubeFin.Core              Endpoint base, Result/Error types, JWT settings, OpenAPI helpers
Shared/QubeFin.Persistence       Scaffolded EF Core entities and QubeFinDataContext (one database for all services)
Host/QubeFin.AppHost             Aspire host that runs the services
Host/QubeFin.ServiceDefaults     Shared telemetry, health and resilience defaults
```

Dependency direction: `Api → Application → Persistence → Shared`. `Api` also references `Infrastructure`.

| Project | Key packages |
| --- | --- |
| Api | Microsoft.AspNetCore.OpenApi, Scalar.AspNetCore |
| Application | MediatR 14, FluentValidation 12 |
| Infrastructure | Microsoft.AspNetCore.Authentication.JwtBearer |
| Persistence | EF Core (SQL Server, NetTopologySuite) through `QubeFin.Persistence` |

Target framework: .NET 10.

---

## 2. Request pipeline

1. **Endpoint** (`QubeFin.Loan.Api/EndPoints/*.cs`) receives the request. Each class implements `IEndpoint`;
   `AddEndpoints(assembly)` and `MapEndpoints()` in `Program.cs` register all of them. Every route calls
   `.RequireAuthorization()` (JWT bearer).
2. The endpoint sends a MediatR **command** (changes data) or **query** (reads data).
3. `ValidationBehavior<,>` runs the FluentValidation validator for that request. Failures throw
   `ValidationException`, which `GlobalExceptionHandler` turns into HTTP 400 with an `errors` list.
4. The **handler** applies the business rules, uses a repository or `QubeFinDataContext`, and saves through
   `IUnitOfWork`.
5. Handlers return a FluentResults `Result<T>`. `ToHttpResult()` maps it:

| Result | HTTP |
| --- | --- |
| Success with a value | 200 with the value as JSON |
| `ValidationError` | 400 with the error |
| `RecordNotFoundError` | 404 |
| `UnauthorizedError` | 401 |
| `ForbiddenError` | 403 |
| any other error | 500 problem details |

Each use case lives in one file with three regions: `COMMAND` / `QUERY`, `VALIDATION`, `HANDLER`.

API documentation is served by the running service: OpenAPI at `/openapi`, Swagger UI and Scalar
(title "QubeFin Loan API").

---

## 3. Domain model

All tables are in the **`Loan`** schema of the shared SQL Server database.

```
Tbl_LoanType ──< Tbl_LoanProduct >── Tbl_LoanProductBranch ──> organization unit (branch)
                      │
                      ├──< Tbl_LoanSettingParameter      interest, amount, tenure parameters (dated)
                      ├──< Tbl_LoanProductStep >── Tbl_ApplicationStep   steps used by the product
                      └──< Tbl_LoanWorkflow  (one row per stage)
                               ├──< Tbl_LoanWorkflowStep >── Tbl_ApplicationStep
                               ├──< Tbl_LoanWorkflowDocument >── Tbl_ApplicationDocument
                               └──< Tbl_LoanApplicationWorkflow   (applications that went through the stage)
```

| Table | Purpose |
| --- | --- |
| `Tbl_LoanType` | Product category (name, alias, active flag). |
| `Tbl_LoanProduct` | The product: name, alias, generated code, category, active flag, audit fields. |
| `Tbl_LoanProductBranch` | Branches (organization units) where the product is offered. |
| `Tbl_LoanSettingParameter` | Dated parameters: interest rates, calculation method, loan amount range, tenure. |
| `Tbl_ApplicationStep` | Master list of application screens, with `Category`, `Description` (the step name) and `Sequence`. |
| `Tbl_ApplicationDocument` | Master list of documents. |
| `Tbl_LoanProductStep` | Steps selected for a product. |
| `Tbl_LoanWorkflow` | One row per approval stage (see below). |
| `Tbl_LoanWorkflowStep` | Steps a stage works on, with `IsEditable`. |
| `Tbl_LoanWorkflowDocument` | Documents a stage handles, with `IsUploadPermission` and `IsMandatory`. |

### Approval workflow rules

A stage is one `Tbl_LoanWorkflow` row: `PostId` (the role), `Sequence` (the level), `IsReverse`,
`IsApprovalAccess`, `IsAutofill`, `WorkflowStatus` (the text shown to users) and `IsActive`.

- **Level = `Sequence`.** Stages with the same sequence run in parallel.
- **Reverse stage.** A send-back or correction stage is its own row with `IsReverse = true`. It is not
  nested under another stage, but it must share the sequence of a forward stage.
- **Steps for a stage** must already be selected on the product (`Tbl_LoanProductStep`).
- **Removing a product step** also removes it from every stage of that product.
- **Inactive stages** (`IsActive = false`) are ignored by all queries and checks. See delete rules below.

---

## 4. API reference

Base path: the service is reached through the gateway as `/loan-api/...`. All routes need a JWT bearer token.

### 4.1 Loan products and types (`LoanProductEndpoints`)

| Method and path | Purpose |
| --- | --- |
| `GET loan-products` | All loan products. |
| `POST loan-products/search` | Paged, filtered list (name, code, category). Body: `LoanProductSearchParam`. |
| `GET loan-types` | Active categories (for dropdowns). |
| `POST loan-types` | Create a category (`name`, `alias`, `isActive`). |
| `GET loan-products/{id}` | View model: basic details, parameters summary, branches, audit info. |
| `GET loan-products/basic-details/{id}` | Basic details for editing. |
| `POST loan-products` | Create a product (basic details). Returns id, generated code and a message. |
| `PUT loan-products/basic/{id}` | Update basic details. |
| `GET loan-products/parameters/{id}` | Dated setting parameters (interest, amount, tenure) of the product. |
| `PUT loan-products/parameters/{id}` | Save the setting parameters. Body: `UpdateLoanSettingParametersRequest { parameters }`. |
| `GET loan-products/{id}/ledger-mapping` | The 11 general ledgers the product posts to, each with its "Code - Description" (see 4.1a). |
| `PUT loan-products/{id}/ledger-mapping` | Save the ledger mapping. Same body shape as the GET; only each `ledgerId` is read. |
| `GET loan-products/{id}/rules` | Repayment, collection and eligibility rules of the product (see 4.1b). |
| `PUT loan-products/{id}/rules` | Save the rules. Same body shape as the GET. |

Create/update body (`LoanProductBasicRequest`): `name` (max 100), `alias` (max 20), `loanTypeId`,
`isActive`, `orgUnitIds` (at least one branch).

Rules on create: the name must be unique; the category must exist; the product code is generated as
`ALIAS/CATEGORYALIAS/MM/YYYY` (for example `KCC/AGRL/12/2026`) and must be unique.

The product endpoints carry no step or workflow data. Steps and stages are served only by the routes in 4.2 and 4.3;
the view page loads its workflow panel from `GET loan-products/{id}/workflows`.

### 4.1a Ledger mapping

The product row (`Tbl_LoanProduct`) stores the ledger ids; the ledgers themselves are in `Tbl_AccountLedger` (managed by the
Finance service). The Loan API only reads and writes the ids and checks that the ledgers exist. There is no account group in this API.

| Field in the body | Column | Required |
| --- | --- | --- |
| `principalGlAccount` | `PrincipalGLAccount` | yes |
| `interestGlAccount` | `InterestGLAccount` | yes |
| `processingFeesGlAccount` | `ProcessingFeesGLAccount` | no |
| `documentationGlAccount` | `DocumentationGLAccount` | no |
| `insuranceGlAccount` | `InsuranceGLAccount` | no |
| `sgstGlAccount` | `SGSTGGLAccount` | no |
| `cgstGlAccount` | `CGSTGLAccount` | no |
| `igstGlAccount` | `IGSTGLAccount` | no |
| `loanWriteOffGlAccount` | `LoanWriteOffGLAccount` | no |
| `loanRecoveryGlAccount` | `LoanRecoveryGLAccount` | no |
| `roundoffGlAccount` | `RoundoffGLAccount` | no |

Each field is `{ ledgerId, ledgerName }`. On save only `ledgerId` is used; an empty id clears an optional ledger.
On read, `ledgerName` ("Code - Description") is filled from the ledger so the dropdown can show it straight away.

Rules (`SaveLoanLedgerMapping.cs`): principal and interest are required; every selected ledger must exist; the product
must exist (404 otherwise). The dropdown data comes from the Finance API: `GET account-ledgers?searchText=&limit=`
(see `Microservices/Finance/README.md`).

### 4.1a1 Parameter versions (Effected From and Effected To)

A tenure (unit plus number, for example 12 Months) can have several parameter records, each valid from its `effectedFrom` date. They are the versions of that tenure.

- `effectedTo` is set by the system, not typed by the user. On save, for each tenure the records are ordered by `effectedFrom` and every record except the latest gets `effectedTo` = the next record's `effectedFrom` minus 1 day. A value sent by the client is kept only when it is earlier than that.
- The latest record keeps the `effectedTo` sent with it: empty (ongoing), or an earlier end date when the record was deleted (see below).
- Two records of the same tenure cannot have the same `effectedFrom` (400).
- A parameter that has already started (`effectedFrom` is today or earlier) is locked. Only its `effectedTo` can change; any other change returns 400 ("add a new version instead"). It cannot be removed from the request.
- A new parameter or version cannot start before today, and an upcoming parameter cannot be moved before today.
- Delete: a parameter not yet saved is simply not sent. A saved parameter that already started is sent with `effectedTo` = yesterday, so it stays as history (status Ended). A saved parameter that starts today or later is removed. The last active or upcoming tenure cannot be deleted.

The Parameters step shows one card per tenure with its versions, newest first:
- Add new version: copies the latest version, and the user chooses the start date (tomorrow by default). The version before it ends the day before automatically.
- Upcoming versions can be edited or removed; removing the newest one reopens the version before it when the system had closed it for that version.
- Active and ended versions are read-only.
- Duplicate tenure: copies the current version's values into a new tenure option (no history); the user sets a different tenure. The same unit and tenure cannot be added twice, a new version is added to the existing tenure instead.

### 4.1b Rules and eligibility

The rules are columns of `Tbl_LoanProduct`. They are read and saved only by `loan-products/{id}/rules`; create and the basic-details update do not touch them.

| Section | Fields |
| --- | --- |
| Repayment and collection | `methodology`, `topupAllowed`, `moratoriumPeriodInMonth`, `partialCollectionAllowed`, `advanceCollectionAllowed`, `prepaymentCollectionAllowed` |
| Applicant eligibility | `minApplicantAge`, `maxApplicantAge`, `minCoApplicantAge`, `maxCoApplicantAge`, `residenceType`, `minResidencePeriodInMonth`, `minBusinessExperienceInMonth`, `maxDistanceFromBranch` |
| Income and credit checks | `maxHouseholdIncome`, `maxFoirPercent`, `maxHouseholdIndebtedness`, `maxNumberOfLenders`, `nomineeRequired`, `groupMembershipRequired`, `creditBureauCheck`, `maxBureauReportValidityInDays` |
| Eligibility checks BR005 to BR012 | `maxExistingOverdueAmount`, `writtenOffCheck`, `kycVerificationRequired`, `duplicateCustomerCheck`, `residenceVerificationRequired`, `groupRecognitionTestRequired`, `negativeLocationCheck`, `bankAccountVerificationRequired` |

The limits `maxHouseholdIncome` (BR001), `maxFoirPercent` (BR002), `maxHouseholdIndebtedness` (BR003) and `maxNumberOfLenders` (BR004) are also eligibility checks (Hard Stop). The action taken when a check fails is fixed in code per rule, not stored:
BR005 Reject / Refer; BR006, BR008, BR011 Hard Stop; BR007, BR009, BR010, BR012 Hold. For BR006, BR008 and BR011 a `true` flag means the case is **not permitted**; for BR007, BR009, BR010 and BR012 `true` means the verification must be completed.
BR010 applies only to JLG and SHG products. `maxExistingOverdueAmount` is null when there is no limit. The columns are added by `Scripts/add-loan-product-eligibility-checks.sql`. These fields are stored only; no application-time evaluation exists yet.

Optional limits (`residenceType`, the `min...InMonth` periods, `maxDistanceFromBranch`, the household and FOIR limits, `maxNumberOfLenders`) are null when there is no limit.

Rules (`SaveLoanProductRules.cs`): `methodology` is required (max 50); applicant ages are 1 to 120 and the maximum cannot be below the minimum;
co-applicant ages are 0 to 120 with the same min/max rule; `maxFoirPercent` is 0 to 100; `maxExistingOverdueAmount` cannot be negative; amounts, periods and counts cannot be negative;
`maxBureauReportValidityInDays` must be above 0 when `creditBureauCheck` is on; the product must exist (404 otherwise).
Existing products start with 0 in the age fields and an empty methodology, so the form asks for them on first save.

### 4.1c Credit assessment

Set up per product from the policy document (parts J, K and L). Read and saved only by `loan-products/{id}/credit-assessment`.

| Route | Purpose |
| --- | --- |
| `GET loan-products/{id}/credit-assessment` | Returns `LoanCreditAssessmentResponse`. A product with nothing saved gets the policy defaults (`isDefault = true`). `?defaults=true` returns the defaults even when something is saved (used by "reset to policy values"). |
| `PUT loan-products/{id}/credit-assessment` | Saves `LoanCreditAssessmentRequest`; the saved setup is made equal to the body. |

| Part | Stored in | Content |
| --- | --- | --- |
| J Assessment parameters | `Tbl_LoanProductAssessmentParameter` | 11 parameters, each `R` (Required), `O` (Optional) or `N` (Not required) |
| K Risk score | `Tbl_LoanProductScoreParameter`, `Tbl_LoanProductScoreBand` | 12 parameters in 3 groups; each answer has its points (out of 50). `Number` parameters keep a `minValue` / `maxValue` range per answer, `Option` parameters named answers |
| L Loan ceiling | `Tbl_LoanProductCeilingBand` | Grades A to E with score and Equifax ranges, decision, % of household income and loan ceiling; the maximum outstanding loans (`maxOutstandingLimit`) is the same for every grade |

Rules (`SaveLoanCreditAssessment.cs`): codes are capital letters, digits and underscores and must be unique; `requirement` is R, O or N; `inputType` is Number or Option;
a parameter has 1 to 5 answers with different labels and points from 0 to 100; Number answers need a lowest or highest value (lowest not above highest), Option answers have none;
risk grades are unique, scores are 0 to 100, Equifax scores 0 to 1000, score ranges cannot overlap; percent of income is 0 to 100; `incomePercent` and `maxLoanCeiling` are given together, or both left empty for a grade that gets no loan (E);
the product must exist (404 otherwise). A stored minimum of 0 is returned as null (no lower limit).

The tables are created by `Scripts/create-loan-credit-assessment-tables.sql`; `Scripts/credit-assessment-queries.sql` has example queries that join the loan product.
Only the setup is stored. Scoring a member and working out the loan amount are not built yet.

### 4.2 Application steps of a product (`LoanWorkflowEndpoints`)

| Method and path | Purpose |
| --- | --- |
| `GET loan-products/{id}/application-steps` | Every application step with `isSelect` set for the ones the product uses. |
| `PUT loan-products/{id}/application-steps` | Replace the product's selected steps. |

Body of the PUT is the same shape the GET returns (`LoanProductStepModel`):
`{ loanProductId, loanProductName, applicationSteps: [{ id, stepName, category, isSelect, ... }] }`.
Only items with `isSelect = true` are kept. Unselected steps are removed from the product and from its stages.

### 4.3 Approval workflow

| Method and path | Purpose |
| --- | --- |
| `GET loan-products/{id}/workflows` | Active stages ordered by level, with step and document counts. |
| `GET loan-products/{id}/workflows/steps?workflowId=` | The product's steps flagged with the ones selected for that stage (omit `workflowId` for a new stage). |
| `GET loan-products/{id}/workflows/documents?workflowId=` | All documents flagged for that stage. |
| `GET loan-products/{id}/workflows/{workflowId}` | One stage. |
| `POST loan-products/{id}/workflows` | Create a stage. |
| `PUT loan-products/{id}/workflows/{workflowId}` | Update a stage. |
| `PUT loan-products/{id}/workflows/reorder` | Set the level of several stages in one transaction. Body: `[{ loanWorkflowId, sequence }]`. |
| `DELETE loan-products/{id}/workflows/{workflowId}` | Delete or deactivate a stage. |
| `GET application-documents` | Document master list. |

Save body (`SaveLoanWorkflowRequest.LoanWorkflow`):

```json
{
  "loanWorkflowId": "00000000-0000-0000-0000-000000000000",
  "postId": "<guid>",
  "sequence": 2,
  "isReverse": false,
  "isApprovalAccess": true,
  "isAutofill": false,
  "workflowStatus": "Data checking by CM",
  "postSteps":        [ { "id": "<stepId>", "isSelect": true, "isEditable": true } ],
  "postReverseSteps": [],
  "postDocuments":    [ { "documentId": "<docId>", "isSelect": true, "isUploadPermission": true, "isMandatory": true } ]
}
```

Save rules (`SaveLoanWorkflow.cs`):
- `postId`, `sequence` (greater than 0) and `workflowStatus` (up to 100 characters) are required.
- The post, the product, the selected steps (must belong to the product) and the documents must exist.
- For a reverse stage the steps are read from `postReverseSteps`, otherwise from `postSteps`. Both are stored in
  `Tbl_LoanWorkflowStep`.
- A reverse stage is refused if no forward stage exists at its level.
- When a lone forward stage moves to another level, the reverse stages of its old level move with it.
- Saving replaces all steps and documents of the stage. New stages are created with `IsActive = true`.

Delete rules (`DeleteLoanWorkflow.cs`):
- The last forward stage of a level cannot be deleted while reverse stages still sit on that level.
- A stage used by loan applications (`Tbl_LoanApplicationWorkflow`) is **deactivated** (`IsActive = false`); its steps
  and documents stay for history.
- An unused stage is **deleted** from the database together with its steps and documents.

Reorder rules (`ReorderLoanWorkflows.cs`): every listed stage must belong to the product, and after the change each
reverse stage must still share a level with a forward stage, otherwise nothing is saved.

---

### 4.4 Loan purposes and sub purposes (`LoanPurposeEndpoints`)

| Method and path | Purpose |
| --- | --- |
| `GET loan-purposes/summary` | Counts of purposes and sub purposes; `inactiveCount` adds inactive purposes and inactive sub purposes together. |
| `GET loan-purposes/dropdown` | All purposes, ordered by name. |
| `POST loan-purposes/search` | `searchText`, `isActive`, `skip`, `take` (1 to 100). Newest first. |
| `POST loan-purposes/save` | Creates (no `id`) or updates a purpose. |
| `POST loan-sub-purposes/search` | As above, for one `purposeId`. Oldest first. |
| `POST loan-sub-purposes/save` | Creates or updates a sub purpose. |

Names are required, at most 200 characters, and unique (ignoring case); a sub purpose name is unique within its purpose.
A duplicate name, an unknown `purposeId` or an unknown `id` currently returns 500 with the reason in `detail` (the handlers use `Result.Fail`). Uniqueness is checked by the handlers only; there is no unique index.
The tables are `Loan.Tbl_LoanPurpose` and `Loan.Tbl_LoanSubPurpose`.

## 5. Where things live

| Task | File |
| --- | --- |
| Add or change a route | `QubeFin.Loan.Api/EndPoints/*.cs` |
| Product use cases | `QubeFin.Loan.Application/LoanProducts/{Commands,Queries,Models}` (ledger mapping: `GetLoanLedgerMapping.cs`, `SaveLoanLedgerMapping.cs`; rules: `GetLoanProductRules.cs`, `SaveLoanProductRules.cs`) |
| Workflow use cases | `QubeFin.Loan.Application/LoanWorkflows/{Commands,Queries,Models}` |
| Workflow data access | `QubeFin.Loan.Persistence/Repositories/LoanWorkflowRepository.cs` |
| Product data access | `QubeFin.Loan.Persistence/Repositories/LoanProductRepository.cs` |
| Credit assessment use cases | `QubeFin.Loan.Application/LoanProducts/{Commands,Queries,Models}` (`GetLoanCreditAssessment.cs`, `SaveLoanCreditAssessment.cs`, `LoanCreditAssessmentRequest.cs`, `LoanCreditAssessmentResponse.cs`, `LoanCreditAssessmentDefaults.cs`) |
| Credit assessment data access | `QubeFin.Loan.Persistence/Repositories/LoanCreditAssessmentRepository.cs` |
| DI registration | `*/DependencyInjection.cs` (Application, Persistence, Infrastructure) |
| Error to HTTP mapping | `Shared/QubeFin.Core/Results/ResultExtensions.cs` |
| Entities and mappings | `Shared/QubeFin.Persistence/Entities`, `QubeFinDataContext.cs` |

### Adding a new use case

1. Create `Commands/MyThing.cs` (or `Queries/`) with the request record, a validator and a handler, using the
   same three regions as the existing files.
2. Add a repository method if the data access is reusable, and register new repositories in `Persistence/DependencyInjection.cs`.
3. Add the route to an `IEndpoint` class with `.WithSummary`, `.WithTags` and `.RequireAuthorization()`.
4. Return `ValidationError` / `RecordNotFoundError` from the handler instead of throwing for expected failures.

---

## 6. Running locally

- The service runs under the Aspire host (`Host/QubeFin.AppHost`), or on its own:
  `dotnet run --project Microservices/Loan/QubeFin.Loan.Api`.
- Configuration comes from the service's `appsettings*.json` or user secrets: the `DataConnection` connection string
  and the `JwtSettings` section. Do not commit real credentials.
- Stop the running API before rebuilding. A running instance locks the project DLLs (`MSB3021`/`MSB3027` errors).

### Updating the EF Core model after a database change

Run the scaffold from the **Package Manager Console** with the startup project set to `QubeFin.Auth.Api` (the only
project that references the EF Design/Tools packages) and the default project set to `Shared/QubeFin.Persistence`,
and make sure no API is running. Entities and `QubeFinDataContext.cs` are regenerated, so review the diff and
re-apply any manual edits.

---

## 7. Known gaps and notes

- No role-based permission checks on workflow endpoints: any signed-in user can change a product's workflow.
- Workflow tables have no created/modified-by columns, so changes are not audited.
- Editing a stage that applications already use is allowed and affects in-flight applications.
- Levels can have gaps (for example 1, 2, 9) after deletes; reordering renumbers them.
- Stages that were created before the `IsActive` filter was added may be stored with `IsActive = 0` and then
  disappear. Fix with:

  ```sql
  UPDATE Loan.Tbl_LoanWorkflow SET IsActive = 1 WHERE LoanProductId = '<product id>';
  ```

  Check first that none of those stages was meant to be inactive.
- **API usage audit (checked against the Angular app):**
  - The parameters routes (`loan-products/parameters/{id}`) exist and are used by the Parameters tab.
  - Application steps are served only by `loan-products/{id}/application-steps` (4.2). The older
    `loan-products/steps/{id}` routes were removed as duplicates; step and workflow routes do not belong in `LoanProductEndpoints`.
  - Not used by the app: `GET loan-products` (the list uses `POST loan-products/search`),
    `GET loan-products/{id}/workflows/{workflowId}` (the stage dialog uses the list and the steps/documents routes)
    and `GET application-documents` (documents come from `.../workflows/documents`). They are harmless but can be removed.
  - Overlap: `GET loan-products/{id}` (view) and `GET loan-products/basic-details/{id}` (edit) return similar basic
    data for different screens; keep both or merge later.
- There are no automated tests for the loan handlers yet. Good first targets: save-workflow level rules, delete
  (used vs unused) and reorder.
- See `LOAN_PRODUCT_REVIEW.md` in the repository root for the latest review, test results and suggestions.
