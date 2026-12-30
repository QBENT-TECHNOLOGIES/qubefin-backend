# QubeFin Loan Service (Backend)

The Loan microservice manages **loan products** and their **approval workflow**: the product's basic details, which application steps it uses, and which roles (posts) approve it, level by level. It also supports the loan-requirement stage of Business Sourcing.

It is an ASP.NET minimal-API service built with Clean Architecture, MediatR and EF Core.

> **Current scope:** Loan product master data, product configuration, approval workflow, loan purposes/sub-purposes, and Business Sourcing loan requirements. Full loan application processing, approval execution, disbursement and collection are not yet implemented by this service, although related tables exist in the shared database.

---

## 1. Solution layout

```text
Microservices/Loan
├── QubeFin.Loan.Api             HTTP layer: Program.cs and endpoint classes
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
|---|---|
| Api | Microsoft.AspNetCore.OpenApi, Scalar.AspNetCore |
| Application | MediatR 14, FluentValidation 12 |
| Infrastructure | Microsoft.AspNetCore.Authentication.JwtBearer |
| Persistence | EF Core (SQL Server, NetTopologySuite) through `QubeFin.Persistence` |

**Target framework:** .NET 10.

---

## 2. Request pipeline

1. **Endpoint** (`QubeFin.Loan.Api/EndPoints/*.cs`) receives the request. Each class implements `IEndpoint`; `AddEndpoints(assembly)` and `MapEndpoints()` in `Program.cs` register all endpoints. Every route calls `.RequireAuthorization()` (JWT bearer).
2. The endpoint sends a MediatR **command** (changes data) or **query** (reads data).
3. `ValidationBehavior<,>` runs the FluentValidation validator for that request. Failures throw `ValidationException`, which `GlobalExceptionHandler` turns into HTTP 400 with an `errors` list.
4. The **handler** applies business rules, uses a repository or `QubeFinDataContext`, and saves through `IUnitOfWork`.
5. Handlers return a FluentResults `Result<T>`. `ToHttpResult()` maps it:

| Result | HTTP |
|---|---|
| Success with a value | 200 with the value as JSON |
| `ValidationError` | 400 with the error |
| `RecordNotFoundError` | 404 |
| `UnauthorizedError` | 401 |
| `ForbiddenError` | 403 |
| Any other error | 500 problem details |

Each use case lives in one file with three regions: `COMMAND` / `QUERY`, `VALIDATION`, `HANDLER`.

API documentation is served by the running service: OpenAPI at `/openapi`, Swagger UI and Scalar (title **QubeFin Loan API**).

---

## 3. Domain model

All tables are in the **`Loan`** schema of the shared SQL Server database. The model below shows the principal product and workflow relationships; Business Sourcing also uses the loan application tables.

```text
Tbl_LoanType ──< Tbl_LoanProduct >── Tbl_LoanProductBranch ──> organization unit (branch)
                      │
                      ├──< Tbl_LoanSettingParameter
                      ├──< Tbl_LoanProductStep >── Tbl_ApplicationStep
                      ├──< Tbl_LoanWorkflow
                      │        ├──< Tbl_LoanWorkflowStep >── Tbl_ApplicationStep
                      │        ├──< Tbl_LoanWorkflowDocument >── Tbl_ApplicationDocument
                      │        └──< Tbl_LoanApplicationWorkflow
                      ├── Tbl_LoanProductAssessmentParameter
                      ├── Tbl_LoanProductScoreParameter
                      ├── Tbl_LoanProductScoreBand
                      └── Tbl_LoanProductCeilingBand

Tbl_LoanPurpose ──< Tbl_LoanSubPurpose
Tbl_LoanApplication ──> loan requirement captured during Business Sourcing
```

| Table | Purpose |
|---|---|
| `Tbl_LoanType` | Product category (name, alias, active flag). |
| `Tbl_LoanProduct` | Product name, alias, generated code, category, active flag, audit fields, product rules and ledger IDs. |
| `Tbl_LoanProductBranch` | Branches (organization units) where the product is offered. |
| `Tbl_LoanSettingParameter` | Dated parameters: interest rates, calculation method, loan amount range and tenure. |
| `Tbl_ApplicationStep` | Master list of application screens, with `Category`, `Description` (step name) and `Sequence`. |
| `Tbl_ApplicationDocument` | Master list of documents. |
| `Tbl_LoanProductStep` | Steps selected for a product. |
| `Tbl_LoanWorkflow` | One row per approval stage. |
| `Tbl_LoanWorkflowStep` | Steps a stage works on, with `IsEditable`. |
| `Tbl_LoanWorkflowDocument` | Documents a stage handles, with `IsUploadPermission` and `IsMandatory`. |
| `Tbl_LoanApplicationWorkflow` | Application history/reference to workflow stages. |
| `Tbl_LoanProductAssessmentParameter` | Part J assessment parameter configuration. |
| `Tbl_LoanProductScoreParameter` | Part K risk-score parameter configuration. |
| `Tbl_LoanProductScoreBand` | Part K answer/score bands. |
| `Tbl_LoanProductCeilingBand` | Part L loan-ceiling grade bands. |
| `Tbl_LoanPurpose` | Loan purpose master. |
| `Tbl_LoanSubPurpose` | Sub-purpose master linked to a purpose. |
| `Tbl_LoanApplication` | Loan requirement/application record created during Business Sourcing. |

### 3.1 Approval workflow rules

A stage is one `Tbl_LoanWorkflow` row: `PostId` (the role), `Sequence` (the level), `IsReverse`, `IsApprovalAccess`, `IsAutofill`, `WorkflowStatus` (text shown to users) and `IsActive`.

- **Level = `Sequence`.** Stages with the same sequence run in parallel.
- **Reverse stage.** A send-back or correction stage is its own row with `IsReverse = true`. It is not nested under another stage, but it must share the sequence of a forward stage.
- **Steps for a stage** must already be selected on the product (`Tbl_LoanProductStep`).
- **Removing a product step** also removes it from every stage of that product.
- **Inactive stages** (`IsActive = false`) are ignored by all queries and checks. See the delete rules below.

---

## 4. API reference

Base path: the service is reached through the gateway as `/loan-api/...`. All routes need a JWT bearer token.

### 4.1 Loan products and types (`LoanProductEndpoints`)

| Method and path | Purpose |
|---|---|
| `GET loan-products` | All loan products. |
| `POST loan-products/search` | Paged, filtered list (name, code, category). Body: `LoanProductSearchParam`. |
| `GET loan-types` | Active categories (for dropdowns). |
| `POST loan-types` | Create a category (`name`, `alias`, `isActive`). |
| `GET loan-products/{id}` | View model: basic details, parameters summary, branches and audit info. |
| `GET loan-products/basic-details/{id}` | Basic details for editing. |
| `POST loan-products` | Create a product (basic details). Returns ID, generated code and a message. |
| `PUT loan-products/basic/{id}` | Update basic details. |
| `GET loan-products/parameters/{id}` | Dated setting parameters (interest, amount and tenure) of the product. |
| `PUT loan-products/parameters/{id}` | Save setting parameters. Body: `UpdateLoanSettingParametersRequest { parameters }`. |
| `GET loan-products/{id}/ledger-mapping` | The 11 general ledgers the product posts to, each with its `Code - Description`. |
| `PUT loan-products/{id}/ledger-mapping` | Save ledger mapping. Same body shape as GET; only each `ledgerId` is read. |
| `GET loan-products/{id}/rules` | Repayment, collection and eligibility rules of the product. |
| `PUT loan-products/{id}/rules` | Save the rules. Same body shape as GET. |
| `GET loan-products/{id}/credit-assessment` | Read Parts J, K and L credit-assessment setup. |
| `PUT loan-products/{id}/credit-assessment` | Save Parts J, K and L credit-assessment setup. |

Create/update body (`LoanProductBasicRequest`): `name` (max 100), `alias` (max 20), `loanTypeId`, `isActive`, `orgUnitIds` (at least one branch).

Rules on create:
- Product name must be unique.
- Category must exist.
- Product code is generated as `ALIAS/CATEGORYALIAS/MM/YYYY` (for example, `KCC/AGRL/12/2026`) and must be unique.

The product endpoints carry no step or workflow data. Steps and stages are served only by the routes in sections 4.5 and 4.6. The view page loads its workflow panel from `GET loan-products/{id}/workflows`.

#### 4.1.1 Parameter versions (Effected From and Effected To)

A tenure (unit plus number, for example, 12 Months) can have several parameter records, each valid from its `effectedFrom` date. These records are versions of that tenure.

- `effectedTo` is set by the system, not typed by the user. On save, for each tenure the records are ordered by `effectedFrom`; every record except the latest gets `effectedTo` = the next record's `effectedFrom` minus one day. A client-sent value is kept only when it is earlier than that calculated date.
- The latest record keeps the `effectedTo` sent with it: empty (ongoing), or an earlier end date when the record was deleted.
- Two records of the same tenure cannot have the same `effectedFrom` (400).
- A parameter that has already started (`effectedFrom` is today or earlier) is locked. Only its `effectedTo` can change; any other change returns 400 ("add a new version instead"). It cannot be removed from the request.
- A new parameter or version cannot start before today, and an upcoming parameter cannot be moved before today.
- **Delete:** a parameter not yet saved is simply not sent. A saved parameter that already started is sent with `effectedTo` = yesterday, so it stays as history (status Ended). A saved parameter that starts today or later is removed. The last active or upcoming tenure cannot be deleted.

Parameters UI behaviour:
- One card is shown per tenure, with versions newest first.
- **Add new version:** copies the latest version; the user chooses the start date (tomorrow by default). The previous version ends the day before automatically.
- Upcoming versions can be edited or removed. Removing the newest one reopens the version before it when the system had closed it for that version.
- Active and ended versions are read-only.
- **Duplicate tenure:** copies the current version's values into a new tenure option (no history); the user sets a different tenure. The same unit and tenure cannot be added twice; a new version must be added to the existing tenure instead.

#### 4.1.2 Ledger mapping

The product row (`Tbl_LoanProduct`) stores ledger IDs; the ledgers themselves are in `Tbl_AccountLedger` (managed by the Finance service). The Loan API only reads and writes the IDs and checks that the ledgers exist. There is no account group in this API.

| Field in body | Column | Required |
|---|---|---|
| `principalGlAccount` | `PrincipalGLAccount` | Yes |
| `interestGlAccount` | `InterestGLAccount` | Yes |
| `processingFeesGlAccount` | `ProcessingFeesGLAccount` | No |
| `documentationGlAccount` | `DocumentationGlAccount` | No |
| `insuranceGlAccount` | `InsuranceGLAccount` | No |
| `sgstGlAccount` | `SGSTGGLAccount` | No |
| `cgstGlAccount` | `CGSTGLAccount` | No |
| `igstGlAccount` | `IGSTGLAccount` | No |
| `loanWriteOffGlAccount` | `LoanWriteOffGLAccount` | No |
| `loanRecoveryGlAccount` | `LoanRecoveryGLAccount` | No |
| `roundoffGlAccount` | `RoundoffGLAccount` | No |

Each field is `{ ledgerId, ledgerName }`. On save only `ledgerId` is used; an empty ID clears an optional ledger. On read, `ledgerName` (`Code - Description`) is filled from the ledger so the dropdown can show it immediately.

Rules (`SaveLoanLedgerMapping.cs`):
- Principal and interest ledgers are required.
- Every selected ledger must exist.
- The product must exist (404 otherwise).

The dropdown data comes from the Finance API: `GET account-ledgers?searchText=&limit=` (see `Microservices/Finance/README.md`).

#### 4.1.3 Product rules and eligibility

Rules are columns of `Tbl_LoanProduct`. They are read and saved only by `loan-products/{id}/rules`; create and basic-details update do not touch them.

| Section | Fields |
|---|---|
| Repayment and collection | `methodology`, `topupAllowed`, `moratoriumPeriodInMonth`, `partialCollectionAllowed`, `advanceCollectionAllowed`, `prepaymentCollectionAllowed` |
| Applicant eligibility | `minApplicantAge`, `maxApplicantAge`, `minCoApplicantAge`, `maxCoApplicantAge`, `residenceType`, `minResidencePeriodInMonth`, `minBusinessExperienceInMonth`, `maxDistanceFromBranch` |
| Income and credit checks | `maxHouseholdIncome`, `maxFoirPercent`, `maxHouseholdIndebtedness`, `maxNumberOfLenders`, `nomineeRequired`, `groupMembershipRequired`, `creditBureauCheck`, `maxBureauReportValidityInDays` |
| Eligibility checks BR005–BR012 | `maxExistingOverdueAmount`, `writtenOffCheck`, `kycVerificationRequired`, `duplicateCustomerCheck`, `residenceVerificationRequired`, `groupRecognitionTestRequired`, `negativeLocationCheck`, `bankAccountVerificationRequired` |

The limits `maxHouseholdIncome` (BR001), `maxFoirPercent` (BR002), `maxHouseholdIndebtedness` (BR003) and `maxNumberOfLenders` (BR004) are also eligibility checks (Hard Stop).

Action taken when a check fails is fixed in code per rule, not stored:

| Rule | Failure action / meaning |
|---|---|
| BR001–BR004 | Hard Stop |
| BR005 | Reject / Refer |
| BR006, BR008, BR011 | Hard Stop; a `true` flag means the case is **not permitted** |
| BR007, BR009, BR010, BR012 | Hold; a `true` flag means the verification must be completed |

Additional rules:
- BR010 applies only to JLG and SHG products.
- `maxExistingOverdueAmount` is null when there is no limit.
- The columns are added by `Scripts/add-loan-product-eligibility-checks.sql`.
- These fields are stored only; no application-time evaluation exists yet.
- Optional limits (`residenceType`, the `min...InMonth` periods, `maxDistanceFromBranch`, household and FOIR limits, and `maxNumberOfLenders`) are null when there is no limit.

Rules (`SaveLoanProductRules.cs`):
- `methodology` is required (max 50).
- Applicant ages are 1 to 120; maximum cannot be below minimum.
- Co-applicant ages are 0 to 120; maximum cannot be below minimum.
- `maxFoirPercent` is 0 to 100.
- Amounts, periods and counts cannot be negative.
- `maxBureauReportValidityInDays` must be above 0 when `creditBureauCheck` is on.
- Product must exist (404 otherwise).

Existing products start with 0 in age fields and an empty methodology, so the form asks for them on first save.

#### 4.1.4 Credit assessment (Parts J, K and L)

Set up per product from the policy document (Parts J, K and L). It is read and saved only by `loan-products/{id}/credit-assessment`.

| Route | Purpose |
|---|---|
| `GET loan-products/{id}/credit-assessment` | Returns `LoanCreditAssessmentResponse`. A product with nothing saved gets policy defaults (`isDefault = true`). `?defaults=true` returns defaults even when something is saved (used by "reset to policy values"). |
| `PUT loan-products/{id}/credit-assessment` | Saves `LoanCreditAssessmentRequest`; the saved setup is made equal to the body. |

| Part | Stored in | Content |
|---|---|---|
| J – Assessment parameters | `Tbl_LoanProductAssessmentParameter` | 11 parameters, each `R` (Required), `O` (Optional) or `N` (Not required). |
| K – Risk score | `Tbl_LoanProductScoreParameter`, `Tbl_LoanProductScoreBand` | 12 parameters in 3 groups; each answer has points (out of 50). `Number` parameters keep a `minValue` / `maxValue` range per answer; `Option` parameters use named answers. |
| L – Loan ceiling | `Tbl_LoanProductCeilingBand` | Grades A to E with score and Equifax ranges, decision, percentage of household income and loan ceiling; maximum outstanding loans (`maxOutstandingLimit`) is the same for every grade. |

Rules (`SaveLoanCreditAssessment.cs`):
- Codes are capital letters, digits and underscores and must be unique.
- `requirement` is R, O or N.
- `inputType` is Number or Option.
- A parameter has 1 to 5 answers with different labels and points from 0 to 100.
- Number answers need a lowest or highest value (lowest cannot be above highest); Option answers have no numeric range.
- Risk grades are unique; scores are 0 to 100; Equifax scores are 0 to 1000; score ranges cannot overlap.
- Percentage of income is 0 to 100.
- `incomePercent` and `maxLoanCeiling` are supplied together, or both left empty for a grade that gets no loan (E).
- Product must exist (404 otherwise).
- A stored minimum of 0 is returned as null (no lower limit).

Database scripts:
- Tables: `Scripts/create-loan-credit-assessment-tables.sql`.
- Example queries: `Scripts/credit-assessment-queries.sql`.

Only the setup is stored. Scoring a member and calculating the loan amount are not built yet.

---

### 4.2 Business Sourcing: loan requirement (`LoanApplicationEndpoints`)

Used by the mobile app, step 4 of Business Sourcing. All routes are tagged **Business Sourcing**.

| Method and path | Purpose |
|---|---|
| `GET loan-types/{id}/products` | Active products of a loan type (category). Categories come from `GET loan-types`. |
| `GET loan-purposes/{id}/sub-purposes` | Active sub-purposes of a purpose. Purposes come from `GET loan-purposes/dropdown`. |
| `POST loan-applications/requirement` | Saves the requirement. The first save creates `Tbl_LoanApplication` (number `WGLA/yy/000001`; sequence restarts every year). Later saves change it until it is submitted. |
| `GET loan-applications/requirement/{memberId}` | Returns the member's saved requirement, or null. `isLocked` is true once the application is submitted. |

Save rules:
- Rate, amount limits and fees come from the product parameters (`loan-products/parameters/{id}`) in force today for the tenure. Tenure is in months; a tenure in years is converted.
- Caller sends only member, product, purpose, sub-purpose, amount and tenure.
- Server fills group, branch and designation from the member.
- Server stores the rate in `ApprovedInterestRate`, tenure in `ApprovedInstallmentPeriod`, and the reducing-balance monthly instalment in `ProposedEmi`.
- Server stores processing fee, its taxes, documentation charge and `TotalCharges`.
- Insurance charge is not stored yet.

---

#### Loan Applications page: list and summary (`LoanApplicationEndpoints`)

| Method and path | Purpose |
|---|---|
| `POST loan-applications/search` | Body: `status` (Pending, Submitted, Disbursed, Rejected), `organizationUnitId?`, `searchText?`, `sortOn`, `sortDirection`, `pageIndex`, `pageSize` (1 to 100). Returns `{ results, totalRecords }`. |
| `GET loan-applications/summary?organizationUnitId=` | Card figures for the current month and the four tab counts. |

Both read stored procedures that are created by hand in the database (not in the repository). **Pending** means the open workflow stage is the user's, or the application is the user's and not yet submitted. The other statuses are history the user can only view. The procedure limits the rows to what the user may see.

`[Loan].[USP_SearchLoanApplications]` (starting script: `Scripts/USP_SearchLoanApplications.sql`; product and stage are filled, the status, branch, search and visibility filters are still to be written)
- Parameters: `@UserId`, `@EmployeeId` (uniqueidentifier), `@Status` (nvarchar(20)), `@OrganizationUnitId` (uniqueidentifier, null = all), `@SearchText` (nvarchar(100), null = all; applicant name or application number), `@SortOn`, `@SortDirection` (nvarchar), `@PageIndex` (int, from 0), `@PageSize` (int).
- Columns: `ApplicationId`, `ApplicationNo`, `ApplicationDate` (date), `MemberId`, `MemberName`, `CoApplicantName`, `OrganizationUnitId`, `BranchName`, `GroupName`, `GroupCode`, `ProductName`, `Amount` (decimal, not null), `Status` (Draft, Submitted, Approved, Disbursed, Rejected or Cancelled), `StageNo` (int, 0 = not submitted), `StageCount` (int), `StageName`, `CanAct` (bit), `TotalRecords` (int, the count before paging).

`[Loan].[USP_GetLoanApplicationSummary]` (script: `Scripts/USP_GetLoanApplicationSummary.sql`; run it in the database by hand)
- Parameters: `@UserId`, `@EmployeeId`, `@OrganizationUnitId` (null = all), `@FromDate`, `@ToDate` (date; for the card figures only).
- One row of non-null columns: `TotalApplications`, `TotalAmount` (decimal), `InProcessCount`, `SanctionedCount`, `ClosedCount` (cards, within the dates), `PendingCount`, `SubmittedCount`, `DisbursedCount`, `RejectedCount` (tabs, all dates).

---

#### Business Sourcing: income & expense, step 5 (`IncomeExpenseEndpoints`)

| Method and path | Purpose |
|---|---|
| `POST loan-applications/income-expense` | Saves the member's income & expense into `Tbl_LoanIncomeExpance` (one active row per application; later saves change it until the application is submitted). Needs the loan requirement (step 4). |
| `GET loan-applications/income-expense/{memberId}` | Returns the saved row with the calculated values, or null. Read through `[Loan].[USP_GetIncomeExpense]` (script: `Docs/BusinessSourcing/USP_GetIncomeExpense.sql`). `isLocked` is true once submitted. |

Rules: income and expense heads are monthly, the five irregular expenses are yearly. The server calculates (all in `SaveIncomeExpense.cs`, so the rules can be changed in one place):
- monthly expense = regular expenses + irregular expenses / 12; yearly income and expenditure, yearly and monthly surplus from these;
- existing obligation = `existingMonthlyObligation` if sent, else the instalments of the credit report linked to the application, else 0; proposed instalment = the application's `ProposedEmi`;
- net monthly surplus = monthly surplus - existing - proposed; FOIR % = (existing + proposed) / monthly income x 100;
- eligible amount = the loan amount whose reducing-balance instalment equals (monthly income x product `MaxFoirPercent` / 100 - existing), at the requirement's rate and tenure; null when the product has no max FOIR.

The scoring columns of the table (nature of income, stress answers, hard stop ...) are not used yet.

---

### 4.3 Loan purposes and sub-purposes (`LoanPurposeEndpoints`)

| Method and path | Purpose |
|---|---|
| `GET loan-purposes/summary` | Counts of purposes and sub-purposes; `inactiveCount` adds inactive purposes and inactive sub-purposes together. |
| `GET loan-purposes/dropdown` | All purposes, ordered by name. |
| `POST loan-purposes/search` | `searchText`, `isActive`, `skip`, `take` (1 to 100). Newest first. |
| `POST loan-purposes/save` | Creates (no `id`) or updates a purpose. |
| `POST loan-sub-purposes/search` | As above, for one `purposeId`. Oldest first. |
| `POST loan-sub-purposes/save` | Creates or updates a sub-purpose. |

Rules:
- Names are required and at most 200 characters.
- Purpose names are unique ignoring case.
- A sub-purpose name is unique within its purpose.
- A duplicate name, unknown `purposeId` or unknown `id` currently returns 500 with the reason in `detail` (the handlers use `Result.Fail`).
- Uniqueness is checked by handlers only; there is no unique index.

Tables: `Loan.Tbl_LoanPurpose` and `Loan.Tbl_LoanSubPurpose`.

---

### 4.4 Application steps of a product (`LoanWorkflowEndpoints`)

| Method and path | Purpose |
|---|---|
| `GET loan-products/{id}/application-steps` | Every application step, with `isSelect` set for steps used by the product. |
| `PUT loan-products/{id}/application-steps` | Replace the product's selected steps. |

The PUT body has the same shape as the GET response (`LoanProductStepModel`):

```json
{
  "loanProductId": "<guid>",
  "loanProductName": "Example product",
  "applicationSteps": [
    {
      "id": "<stepId>",
      "stepName": "Applicant Details",
      "category": "Applicant",
      "isSelect": true
    }
  ]
}
```

Only items with `isSelect = true` are kept. Unselected steps are removed from the product and from its stages.

---

### 4.5 Approval workflow

| Method and path | Purpose |
|---|---|
| `GET loan-products/{id}/workflows` | Active stages ordered by level, with step and document counts. |
| `GET loan-products/{id}/workflows/steps?workflowId=` | Product steps flagged with the ones selected for that stage (omit `workflowId` for a new stage). |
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
  "postSteps": [
    { "id": "<stepId>", "isSelect": true, "isEditable": true }
  ],
  "postReverseSteps": [],
  "postDocuments": [
    {
      "documentId": "<docId>",
      "isSelect": true,
      "isUploadPermission": true,
      "isMandatory": true
    }
  ]
}
```

Save rules (`SaveLoanWorkflow.cs`):
- `postId`, `sequence` (greater than 0) and `workflowStatus` (up to 100 characters) are required.
- The post, product, selected steps (which must belong to the product) and documents must exist.
- For a reverse stage, steps are read from `postReverseSteps`; otherwise they are read from `postSteps`. Both are stored in `Tbl_LoanWorkflowStep`.
- A reverse stage is refused if no forward stage exists at its level.
- When a lone forward stage moves to another level, the reverse stages of its old level move with it.
- Saving replaces all steps and documents of the stage.
- New stages are created with `IsActive = true`.

Delete rules (`DeleteLoanWorkflow.cs`):
- The last forward stage of a level cannot be deleted while reverse stages still sit on that level.
- A stage used by loan applications (`Tbl_LoanApplicationWorkflow`) is **deactivated** (`IsActive = false`); its steps and documents stay for history.
- An unused stage is **deleted** from the database together with its steps and documents.

Reorder rules (`ReorderLoanWorkflows.cs`):
- Every listed stage must belong to the product.
- After the change, every reverse stage must still share a level with a forward stage; otherwise nothing is saved.

---

## 5. Where things live

| Task | File / location |
|---|---|
| Add or change a route | `QubeFin.Loan.Api/EndPoints/*.cs` |
| Product use cases | `QubeFin.Loan.Application/LoanProducts/{Commands,Queries,Models}` |
| Ledger mapping use cases | `GetLoanLedgerMapping.cs`, `SaveLoanLedgerMapping.cs` |
| Product rules use cases | `GetLoanProductRules.cs`, `SaveLoanProductRules.cs` |
| Credit assessment use cases | `GetLoanCreditAssessment.cs`, `SaveLoanCreditAssessment.cs`, `LoanCreditAssessmentRequest.cs`, `LoanCreditAssessmentResponse.cs`, `LoanCreditAssessmentDefaults.cs` |
| Workflow use cases | `QubeFin.Loan.Application/LoanWorkflows/{Commands,Queries,Models}` |
| Workflow data access | `QubeFin.Loan.Persistence/Repositories/LoanWorkflowRepository.cs` |
| Product data access | `QubeFin.Loan.Persistence/Repositories/LoanProductRepository.cs` |
| Credit assessment data access | `QubeFin.Loan.Persistence/Repositories/LoanCreditAssessmentRepository.cs` |
| DI registration | `*/DependencyInjection.cs` (Application, Persistence, Infrastructure) |
| Error-to-HTTP mapping | `Shared/QubeFin.Core/Results/ResultExtensions.cs` |
| Entities and mappings | `Shared/QubeFin.Persistence/Entities`, `QubeFinDataContext.cs` |
| Eligibility-check columns | `Scripts/add-loan-product-eligibility-checks.sql` |
| Credit-assessment tables | `Scripts/create-loan-credit-assessment-tables.sql` |
| Credit-assessment example queries | `Scripts/credit-assessment-queries.sql` |

### Adding a new use case

1. Create `Commands/MyThing.cs` (or `Queries/`) with the request record, a validator and a handler, using the same three regions as existing files.
2. Add a repository method if data access is reusable, and register new repositories in `Persistence/DependencyInjection.cs`.
3. Add the route to an `IEndpoint` class with `.WithSummary`, `.WithTags` and `.RequireAuthorization()`.
4. Return `ValidationError` / `RecordNotFoundError` from the handler instead of throwing for expected failures.

---

## 6. Running locally

- Run under the Aspire host (`Host/QubeFin.AppHost`), or independently:

  ```bash
  dotnet run --project Microservices/Loan/QubeFin.Loan.Api
  ```

- Configuration comes from the service's `appsettings*.json` or user secrets: the `DataConnection` connection string and `JwtSettings` section. Do not commit real credentials.
- Stop the running API before rebuilding. A running instance can lock project DLLs and cause `MSB3021` / `MSB3027` errors.

### Updating the EF Core model after a database change

Run scaffolding from the **Package Manager Console** with:
- Startup project: `QubeFin.Auth.Api` (the project that references EF Design/Tools packages).
- Default project: `Shared/QubeFin.Persistence`.
- Ensure no API is running.

Entities and `QubeFinDataContext.cs` are regenerated. Review the diff and re-apply any manual edits.

---

## 7. Known gaps, caveats and notes

- No role-based permission checks exist on workflow endpoints: any signed-in user can change a product's workflow.
- Workflow tables have no created/modified-by columns, so workflow changes are not audited.
- Editing a stage already used by applications is allowed and affects in-flight applications.
- Levels can have gaps (for example, 1, 2, 9) after deletes; reordering renumbers them.
- Stages created before the `IsActive` filter was added may be stored with `IsActive = 0` and disappear. Before applying the following repair, check that none of the stages was intentionally inactive:

  ```sql
  UPDATE Loan.Tbl_LoanWorkflow
  SET IsActive = 1
  WHERE LoanProductId = '<product id>';
  ```

### API usage audit (checked against the Angular app)

- Parameter routes (`loan-products/parameters/{id}`) exist and are used by the Parameters tab.
- Application steps are served only by `loan-products/{id}/application-steps`. Older `loan-products/steps/{id}` routes were removed as duplicates; step and workflow routes do not belong in `LoanProductEndpoints`.
- Not used by the app:
  - `GET loan-products` (the list uses `POST loan-products/search`).
  - `GET loan-products/{id}/workflows/{workflowId}` (the stage dialog uses the list and steps/documents routes).
  - `GET application-documents` (documents come from `.../workflows/documents`).

  These endpoints are harmless but can be removed if no other client depends on them.
- `GET loan-products/{id}` (view) and `GET loan-products/basic-details/{id}` (edit) return similar basic data for different screens. Keep both or consider merging later.

### Testing gaps

There are no automated tests for the loan handlers yet. Good first targets:
1. Save-workflow level rules.
2. Workflow deletion (used vs. unused stages).
3. Workflow reorder validation.
4. Parameter versioning and date-boundary rules.
5. Product eligibility and credit-assessment validation.
6. Business Sourcing loan-requirement save/update and lock behaviour.

See `LOAN_PRODUCT_REVIEW.md` in the repository root for the latest review, test results and suggestions.

---

## 8. Scope boundaries

The following capabilities are configured or partially supported, but should not be mistaken for completed runtime business processes:

- Product rules and BR001–BR012 eligibility settings are stored; application-time rule evaluation is not implemented yet.
- Credit-assessment Parts J, K and L are stored; member scoring and loan-ceiling calculation are not implemented yet.
- Business Sourcing captures the loan requirement and calculates the proposed EMI/charges as described above; the complete loan application approval, disbursement and collection lifecycle is outside the current service scope.
- The insurance charge is not stored by the current loan-requirement save flow.
