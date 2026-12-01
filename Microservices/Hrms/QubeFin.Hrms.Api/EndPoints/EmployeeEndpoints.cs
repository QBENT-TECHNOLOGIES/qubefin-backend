using Amazon.Auth.AccessControlPolicy;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using QubeFin.Core.Endpoint;
using QubeFin.Core.Identity;
using QubeFin.Core.Results;
using QubeFin.Hrms.Api.Requests;
using QubeFin.Hrms.Application.Employees.Commands;
using QubeFin.Hrms.Application.Employees.Models;
using QubeFin.Hrms.Application.Employees.Queries;
using QubeFin.Hrms.Application.LeaveApproval.Models;
using System.Security.Claims;

namespace QubeFin.Hrms.Api.Endpoints;

public class EmployeeEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("employees/search", async (IMediator mediator, EmployeeSearchParam searchParam) =>
        {
            var result = await mediator.Send(new GetEmployeesBySearchQuery(searchParam));
            return TypedResults.Ok(result);
        })
        .WithSummary("Search Employees by Free Text, Office Or Designation")
        .RequireAuthorization();

        app.MapPost("employees/records/search", async (ClaimsPrincipal principal, EmployeeRecordSearchRequest request, ISender sender) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Forbid();
            }

            var employeeId = principal.Identity.GetEmployeeId();
            var result = await sender.Send(new GetEmployeeRecordsBySearchQuery(employeeId, request));
            return Results.Ok(result);
        })
        .WithSummary("Search employee records across leave, regularization, prayer, attendance and fitness")
        .WithDescription("Returns one page of a single record type mapped onto a shared row shape, plus the total count of every record type for the same filters.")
        .WithTags("Employees")
        .RequireAuthorization();

        app.MapGet("employees/records/{recordType}/{id:guid}", async (string recordType, Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetEmployeeRecordDetailQuery(recordType, id));
            return result.ToHttpResult();
        })
        .WithSummary("Get a single employee record with its approval trail")
        .WithDescription("Read-only detail for the employee records console. It is not scoped to the caller's designation and carries no approve or reject affordances.")
        .WithTags("Employees")
        .RequireAuthorization();

        app.MapGet("employees/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetEmployeeByIdQuery(id));
            return result.ToHttpResult();
        })
        .WithSummary("Get Employee By Id")
        .RequireAuthorization();

        app.MapPost("employees", async (ClaimsPrincipal principal, [FromForm] PersonalInfoFormRequest request, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }
            var userId = principal.Identity.GetUserId();

            var command = new CreateEmployeeCommand(/*request.Code,*/ request.Salutation, request.FirstName, request.MiddleName, request.LastName, request.FatherName, request.MotherName,
                request.HusbandName, request.DateOfBirth, request.Gender, request.Religion, request.Caste, request.Nationality, request.BloodGroup, request.DisablityType, request.MaritalStatus, userId,
                request.Photo, request.Signature);
            var result = await sender.Send(command);
            return result.ToHttpResult();
        })
        .DisableAntiforgery()
        .WithSummary("Create Employee")
        .RequireAuthorization();

        // ---------- START  GET BY ID -----------//
        app.MapGet("employees/personal-details/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetEmployeePersonalByIdQuery(id));
            return result.ToHttpResult();
        })
        .WithSummary("Get Employee Personal By Id")
        .RequireAuthorization();

        app.MapGet("employees/address-details/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetEmployeeAddressByIdQuery(id));
            return result.ToHttpResult();
        })
        .WithSummary("Get Employee Address By Id")
        .RequireAuthorization();

        app.MapGet("employees/contact-details/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetEmployeeContactByIdQuery(id));
            return result.ToHttpResult();
        })
        .WithSummary("Get Employee Contact Details By Id")
        .RequireAuthorization();

        app.MapGet("employees/official-details/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetEmployeeOfficialByIdQuery(id));
            return result.ToHttpResult();
        })
        .WithSummary("Get Employee Official By Id")
        .RequireAuthorization();

        app.MapGet("employees/referral-details/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetEmployeeReferralQuery(id));
            return result.ToHttpResult();
        })
        .WithSummary("Get Employee Referral By Id")
        .RequireAuthorization();

        app.MapGet("employees/kyc-details/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetEmployeeKycDetailQuery(id));
            return result.ToHttpResult();
        })
        .WithSummary("Get Employee KYC By Id")
        .RequireAuthorization();

        app.MapGet("employees/references/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetEmployeeReferenceQuery(id));
            return result.ToHttpResult();
        })
        .WithSummary("Get Employee References By Id")
        .RequireAuthorization();

        app.MapGet("employees/employments/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetEmployeeEmploymentQuery(id));
            return result.ToHttpResult();
        })
        .WithSummary("Get Employee Employments By Id")
        .RequireAuthorization();

        app.MapGet("employees/dependent-nominees/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetEmployeeDependentNomineeQuery(id));
            return result.ToHttpResult();
        })
        .WithSummary("Get Employee Dependent Nominees By Id")
        .RequireAuthorization();

        app.MapGet("employees/qualifications/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetEmployeeQualificationQuery(id));
            return result.ToHttpResult();
        })
        .WithSummary("Get Employee Qualifications By Id")
        .RequireAuthorization();

        app.MapGet("employees/banking/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetEmployeePayrollByIdQuery(id));
            return result.ToHttpResult();
        })
        .WithSummary("Get Employee Banking Info By Id")
        .RequireAuthorization();


        // ---------- END  GET BY ID -----------//

        app.MapPut("employees/update/personal/{id:guid}", async (ClaimsPrincipal principal, [FromRoute] Guid id, [FromForm] PersonalInfoFormRequest request, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }
            var userId = principal.Identity.GetUserId();

            var command = new UpdateEmployeePersonalCommand(id, /*request.Code,*/ request.Salutation, request.FirstName, request.MiddleName, request.LastName, request.FatherName, request.MotherName, request.HusbandName,
                request.DateOfBirth, request.Gender, request.Religion, request.Caste, request.Nationality, request.BloodGroup, request.DisablityType, request.MaritalStatus, userId,
                request.Photo, request.Signature);
            var result = await sender.Send(command);
            return result.ToHttpResult();
        })
        .DisableAntiforgery()
        .WithSummary("Update Employee Personal data")
        .RequireAuthorization();

        app.MapPut("employees/update/official/{id:guid}", async (ClaimsPrincipal principal, [FromRoute] Guid id, [FromBody] OfficialInfoRequest request, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }
            var userId = principal.Identity.GetUserId();

            var command = new UpdateEmployeeOfficialCommand(id, request, userId);
            var result = await sender.Send(command);
            return result.ToHttpResult();
        })
        .WithSummary("Update Employee Official data")
        .RequireAuthorization();

        app.MapPut("employees/update/referral/{id:guid}", async (ClaimsPrincipal principal, [FromRoute] Guid id, [FromBody] ReferralInfoRequest request, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }
            var userId = principal.Identity.GetUserId();

            var command = new UpdateEmployeeReferralCommand(id, request, userId);
            var result = await sender.Send(command);
            return result.ToHttpResult();
        })
        .WithSummary("Update Employee Referral data")
        .RequireAuthorization();

        app.MapPut("employees/update/contact/{id:guid}", async (ClaimsPrincipal principal, [FromRoute] Guid id, [FromBody] ContactInfoRequest request, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }
            var userId = principal.Identity.GetUserId();

            var command = new UpdateEmployeeContactCommand(id, request.MobileNo, request.PersonalEmail, request.PrimaryEmergencyRelation, request.PrimaryEmergencyName, request.PrimaryEmergencyMobile,
            request.SecondaryEmergencyRelation, request.SecondaryEmergencyName, request.SecondaryEmergencyMobile, userId);
            var result = await sender.Send(command);
            return result.ToHttpResult();
        })
        .WithSummary("Update Employee Contact data")
        .RequireAuthorization();

        app.MapPut("employees/update/address/{id:guid}", async (ClaimsPrincipal principal, [FromRoute] Guid id, [FromBody] AddressInfoRequest request, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }
            var userId = principal.Identity.GetUserId();

            var command = new UpdateEmployeeAddressCommand(id, request?.PresentAddress, request?.PermanentAddress, request?.PresentPermanentAddressSame ?? false, userId);
            var result = await sender.Send(command);
            return result.ToHttpResult();
        })
        .WithSummary("Update Employee Address data")
        .RequireAuthorization();

        app.MapPut("employees/update/kyc/{id:guid}", async (ClaimsPrincipal principal, [FromRoute] Guid id, HttpRequest request, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }
            var userId = principal.Identity.GetUserId();
            if (!request.HasFormContentType) return Results.BadRequest("Invalid content type");

            var form = await request.ReadFormAsync();
            var documents = new List<DocumentDetailRequest>();
            int index = 0;
            while (form.ContainsKey($"documents[{index}].documentName"))
            {
                var doc = new DocumentDetailRequest
                {
                    DocumentName = form[$"documents[{index}].documentName"].ToString(),
                    DocumentNo = form[$"documents[{index}].documentNo"].ToString(),
                    FileName = form[$"documents[{index}].fileName"].ToString(),
                    File = form.Files[$"documents[{index}].file"]
                };

                if (DateTime.TryParse(form[$"documents[{index}].validFrom"], out var validFrom))
                    doc.ValidFrom = validFrom;

                if (DateTime.TryParse(form[$"documents[{index}].validTill"], out var validTill))
                    doc.ValidTill = validTill;

                documents.Add(doc);
                index++;
            }

            var command = new UpdateEmployeeDocumentCommand(id, documents, userId);
            var result = await sender.Send(command);
            return result.ToHttpResult();
            //var command = new UpdateEmployeeDocumentCommand(id, Documents, userId);
            //var result = await sender.Send(command);
            //return result.ToHttpResult();
        })
        .WithSummary("Update Employee Kyc data")
        .RequireAuthorization();

        app.MapPatch("employees/update/references/{id:guid}", async (ClaimsPrincipal principal, [FromRoute] Guid id, [FromBody] List<ReferenceDetailRequest> referenceDetail, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }
            var userId = principal.Identity.GetUserId();

            var command = new UpdateEmployeeReferenceCommand(id, referenceDetail, userId);
            var result = await sender.Send(command);
            return result.ToHttpResult();
        })
        .WithSummary("Update Employee Reference data")
        .RequireAuthorization();

        app.MapPatch("employees/update/employments/{id:guid}", async (ClaimsPrincipal principal, [FromRoute] Guid id, HttpRequest request, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }
            var userId = principal.Identity.GetUserId();
            if (!request.HasFormContentType) return Results.BadRequest("Invalid content type");

            var form = await request.ReadFormAsync();
            var employments = new List<EmploymentDetailRequest>();
            int index = 0;
            while (form.ContainsKey($"employments[{index}].employerName"))
            {
                var emp = new EmploymentDetailRequest
                {
                    EmployerName = form[$"employments[{index}].employerName"].ToString(),
                    Designation = form[$"employments[{index}].designation"].ToString(),
                    JobTitle = form[$"employments[{index}].jobTitle"].ToString(),
                    NocFileName = form[$"employments[{index}].nocFileName"].ToString(),
                    ExpCertFileName = form[$"employments[{index}].expCertFileName"].ToString(),
                    NocFile = form.Files[$"employments[{index}].nocFile"],
                    ExpCertFile = form.Files[$"employments[{index}].expCertFile"]
                };

                if (Guid.TryParse(form[$"employments[{index}].id"], out var empId))
                    emp.Id = empId;

                if (decimal.TryParse(form[$"employments[{index}].lastDrawnSalary"], out var salary))
                    emp.LastDrawnSalary = salary;

                if (DateOnly.TryParse(form[$"employments[{index}].fromDate"], out var fromDate))
                    emp.FromDate = fromDate;

                if (DateOnly.TryParse(form[$"employments[{index}].toDate"], out var toDate))
                    emp.ToDate = toDate;

                employments.Add(emp);
                index++;
            }

            var command = new UpdateEmployeeEmploymentCommand(id, employments, userId);
            var result = await sender.Send(command);
            return result.ToHttpResult();
        }).DisableAntiforgery().WithSummary("Update Employee Employment data")
        .RequireAuthorization();

        app.MapPatch("employees/update/dependent-nominees/{id:guid}", async (ClaimsPrincipal principal, [FromRoute] Guid id, [FromBody] List<DependentNomineeDetailRequest> dependentNominees, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }
            var userId = principal.Identity.GetUserId();

            var command = new UpdateEmployeeDependentNomineeCommand(id, dependentNominees, userId);
            var result = await sender.Send(command);
            return result.ToHttpResult();
        })
        .WithSummary("Update Employee Dependent Nominee data")
        .RequireAuthorization();

        app.MapPatch("employees/update/qualifications/{id:guid}", async (ClaimsPrincipal principal, [FromRoute] Guid id, [FromBody] List<QualificationRequest> employments, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }
            var userId = principal.Identity.GetUserId();

            var command = new UpdateEmployeeQualificationCommand(id, employments, userId);
            var result = await sender.Send(command);
            return result.ToHttpResult();
        })
        .WithSummary("Update Employee Qualification data")
        .RequireAuthorization();

        app.MapPatch("employees/update/banking-info/{id:guid}", async (ClaimsPrincipal principal, [FromRoute] Guid id, [FromBody] BankDetail bankDetail, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }
            var userId = principal.Identity.GetUserId();

            var command = new UpdateEmployeePayrollCommand(id, bankDetail, userId);
            var result = await sender.Send(command);
            return result.ToHttpResult();
        })
        .WithSummary("Update Banking Info data")
        .RequireAuthorization();

        app.MapPost("employees/search-by-text", async (IMediator mediator, SearchTextRequest request) =>
        {
            var result = await mediator.Send(new GetEmployeeBySearchTextQuery(request.SearchText));
            return result.ToHttpResult();
        })
        .WithSummary("Search Employees by Text")
        .RequireAuthorization();
       
        app.MapPost("employees/other-designation-employee", async (ClaimsPrincipal principal, IMediator mediator, SearchTextRequest request) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }
            var employeeId = principal.Identity.GetEmployeeId();
            var result = await mediator.Send(new GetOtherDesignationEmployeesBySearchTextQuery(request.SearchText, employeeId));
            return result.ToHttpResult();
        })
         .WithSummary("Get Other Designation Employees")
         .RequireAuthorization();

        app.MapGet("employees/by-organization-unit/{id:Guid}", async (ISender sender, Guid id) =>
        {
            var result = await sender.Send(new GetOrganizationUnitsWiseEmployeesQuery(id));
            return result.ToHttpResult();
        })
        .WithSummary("Get All Organization Units With Their Employees")
        .RequireAuthorization();

        app.MapGet("employees/hierarchy/{id:guid?}", async (ClaimsPrincipal principal, Guid? id, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }

            var employeeId = id ?? principal.Identity.GetEmployeeId();
            var result = await sender.Send(new GetEmployeeHierarchyQuery(employeeId));
            return result.ToHttpResult();
        })
        .WithSummary("Get Employee Reporting Hierarchy")
        .WithDescription("Tree rooted at the top-most superior (e.g. HOD) down through the employee to all subordinates. Without an id the logged-in employee is used (My team page); with an id that employee is used and the token is ignored (employee list).")
        .WithTags("Employees")
        .RequireAuthorization();

        #region Employee Transfer

        app.MapGet("employees/transfer/{id:guid}", async (ClaimsPrincipal principal, [FromRoute] Guid id, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }
            var command = new GetEmployeeTransferHistoryQuery(id);
            var result = await sender.Send(command);
            return result.ToHttpResult();
        })
        .WithSummary("Get Employee Transfer History")
        .RequireAuthorization();

        app.MapPost("employees/transfer", async (ClaimsPrincipal principal, [FromBody] EmployeeCurrentOfficialInfoRequest request, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }
            var userId = principal.Identity.GetUserId();

            var command = new TransferEmployeeCommand(request, userId);
            var result = await sender.Send(command);
            return result.ToHttpResult();
        })
        .WithSummary("Transfer Employee")
        .RequireAuthorization();
        #endregion

        #region Employee Gross Salary

        app.MapGet("employees/gross-salary/{id:guid}", async (ClaimsPrincipal principal, [FromRoute] Guid id, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }
            var command = new GetEmployeeGrossSalaryHistoryQuery(id);
            var result = await sender.Send(command);
            return result.ToHttpResult();
        })
        .WithSummary("Get Employee Gross Salary History")
        .RequireAuthorization();

        app.MapPost("employees/gross-salary", async (ClaimsPrincipal principal, [FromBody] EmployeeGrossSalaryRequest request, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }

            var command = new SaveEmployeeGrossSalaryCommand(request);
            var result = await sender.Send(command);
            return result.ToHttpResult();
        })
        .WithSummary("Save Employee Gross Salary")
        .RequireAuthorization();

        app.MapPost("employees/get-salary-structure-by-gross", async (ClaimsPrincipal principal, [FromBody] GetSalaryStructureByGrossRequest request, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }

            var query = new GetSalaryStructureByGrossQuery(request.EmployeeId, request.SalaryGradeId, request.GrossSalary, request.PfAmount);
            var result = await sender.Send(query);
            return result.ToHttpResult();
        })
        .WithSummary("Get Salary Structure By Gross")
        .RequireAuthorization();

        app.MapGet("employees/joining-info/{id:guid}", async (ClaimsPrincipal principal, [FromRoute] Guid id, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }
            var query = new GetJoiningInfoQuery(id);
            var result = await sender.Send(query);
            return result.ToHttpResult();
        })
        .WithSummary("Get Employee Joining Info")
        .RequireAuthorization();

        app.MapPost("employees/joining-info",async (ClaimsPrincipal principal, [FromBody] JoiningInfoRequest request, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }
            var userId = principal.Identity.GetUserId();

            var command = new AddJoiningInfoCommand(request, userId);
            var result = await sender.Send(command);
            return result.ToHttpResult();
        })
        .WithSummary("Create / Update Employee Joining Info")
        .RequireAuthorization();

        app.MapPost("employees/joining-info/approval/search", async (ClaimsPrincipal principal, [FromBody] LeaveApprovalSearchRequest request, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }

            var employeeId = principal.Identity.GetEmployeeId();
            var response = await sender.Send(new GetJoiningInfoApprovalsQuery(employeeId, request));
            return Results.Ok(response);
        })
        .WithSummary("Get pending Employee Joining Info approvals with optional filters")
        .RequireAuthorization();

        app.MapPost("employees/joining-info/action", async (ClaimsPrincipal principal, [FromBody] JoiningInfoActionRequest request, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }
            var userId = principal.Identity.GetUserId();

            var command = new JoiningInfoActionCommand(request, userId);
            var result = await sender.Send(command);
            return result.ToHttpResult();
        })
        .WithSummary("Approve / Reject Employee Joining Info")
        .RequireAuthorization();
        #endregion

        #region Employee Documents

        app.MapGet("employees/documents/{id:Guid}", async (ISender sender, Guid id) =>
        {
            var result = await sender.Send(new GetEmployeeDocumentsByIdQuery(id));
            return result.ToHttpResult();
        })
        .WithSummary("Get All Documents By Employee Id")
        .RequireAuthorization();

        #endregion

        #region Employee Company Transfer
        app.MapPost("employees/company-transfer", async (ClaimsPrincipal principal, IMediator mediator, CompanyTransferRequest request) =>
        {
            var userId = principal.Identity.GetUserId();
            var result = await mediator.Send(new CompanyTransferCommand(request, userId));
            return result.ToHttpResult();
        })
        .WithSummary("Transfer Employee to Different Company")
        .WithTags("Employees")
        .RequireAuthorization();
        #endregion
    }
}
