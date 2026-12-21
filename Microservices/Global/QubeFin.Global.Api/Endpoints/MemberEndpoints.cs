using MediatR;
using Microsoft.AspNetCore.Mvc;
using QubeFin.Core.Endpoint;
using QubeFin.Core.Identity;
using QubeFin.Core.Results;
using QubeFin.Global.Api.Requests;
using QubeFin.Global.Application.Members.Commands;
using QubeFin.Global.Application.Members.Models;
using QubeFin.Global.Application.Members.Queries;
using System.Security.Claims;

namespace QubeFin.Global.Api.Endpoints;

public class MemberEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {      

        app.MapGet("members/personal-details/{id:guid}", async ([FromRoute] Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetMemberPersonalDetailsQuery(id));
            return result.ToHttpResult();
        })
        .WithSummary("Get Member Personal Details")
        .RequireAuthorization();

        app.MapGet("members/addresses/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetMemberAddressesQuery(id));
            return result.ToHttpResult();
        })
       .WithSummary("Get Member Addresses")
       .WithTags("Members")
       .RequireAuthorization();

        app.MapGet("members/documents/{id:guid}", async (Guid id, ISender sender, bool masked = false) =>
        {
            var result = await sender.Send(new GetMemberDocumentsQuery(id, masked));
            return result.ToHttpResult();
        })
       .WithSummary("Get Member KYC Documents")
       .WithDescription("The edit form loads it as it is. For a screen that only views the documents, pass masked=true: the Aadhaar number then comes back as XXXX XXXX 1234.")
       .WithTags("Members")
       .RequireAuthorization();

        app.MapGet("members/sourcing-summary", async (ISender sender, ClaimsPrincipal principal) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }

            var result = await sender.Send(new GetMemberSourcingSummaryQuery(principal.Identity.GetUserId(), principal.Identity.GetEmployeeId()));
            return Results.Ok(result);
        })
       .WithSummary("Business Sourcing: Individual summary")
       .WithDescription("The members the user can see and how many of them are active borrowers (a disbursed, non-cancelled loan).")
       .WithTags("Members")
       .RequireAuthorization();

        app.MapPost("members/search", async (ISender sender, ClaimsPrincipal principal, MemberSearchParam searchParam) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }

            var result = await sender.Send(new GetMembersBySearchQuery(searchParam, principal.Identity.GetUserId(), principal.Identity.GetEmployeeId()));
            return TypedResults.Ok(result);
        })
       .WithSummary("Search Members ")
       .RequireAuthorization();

        app.MapPost("members", async (ClaimsPrincipal principal, PersonalInfoRequest request, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }

            var userId = principal.Identity.GetUserId();
            var employeeId = principal.Identity.GetEmployeeId();

            var command = new CreateMemberCommand(
                request.BranchCode,
                request.GroupId,
                request.Salutaion,
                request.FirstName,
                request.MiddleName,
                request.LastName,
                request.GuardianName,
                request.MotherName,
                request.SpouseName,
                request.DateOfBirth,
                request.Gender,
                request.Religion,
                request.Caste,
                request.Nationality,
                request.MaritalStatus,
                request.EducationalQualification,
                request.MobileNo,
                request.AlternateMobileNo,
                userId,
                employeeId);

            var result = await sender.Send(command);
            return result.ToHttpResult();
        })
        .WithSummary("Create Member")
        .RequireAuthorization();

        app.MapPut("members/update/personal/{id:guid}", async ( ClaimsPrincipal principal, [FromRoute] Guid id, PersonalInfoRequest request,  ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }

            var userId = principal.Identity.GetUserId();

            var command = new UpdateMemberPersonalCommand(
                id,
                request.BranchCode,
                request.GroupId,
                request.Salutaion,
                request.FirstName,
                request.MiddleName,
                request.LastName,
                request.GuardianName,
                request.MotherName,
                request.SpouseName,
                request.DateOfBirth,
                request.Gender,
                request.Religion,
                request.Caste,
                request.Nationality,
                request.MaritalStatus,
                request.EducationalQualification,
                request.MobileNo,
                request.AlternateMobileNo,
                userId);

            var result = await sender.Send(command);
            return result.ToHttpResult();
        })
        .WithSummary("Update Member Personal data")
        .RequireAuthorization();

       

        app.MapPut("members/addresses/{id:guid}", async (Guid id, List<MemberAddressRequest> request, ClaimsPrincipal principal, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }

            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new UpdateMemberAddressCommand(id, request, userId));
            return result.ToHttpResult();
        })
        .WithSummary("Update Member Addresses")
        .WithTags("Members")
        .RequireAuthorization();

        app.MapGet("members/{id:guid}/application-form", async (Guid id, ClaimsPrincipal principal, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }

            var result = await sender.Send(new GetMemberApplicationFormQuery(id, principal.Identity.GetEmployeeId()));
            return result.ToHttpResult();
        })
        .WithSummary("Get The Signed Member Application Form Of A Member")
        .WithTags("Members")
        .RequireAuthorization();

        app.MapPost("members/{id:guid}/application-form", async (Guid id, IFormFile file, ClaimsPrincipal principal, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }

            var result = await sender.Send(new UploadMemberApplicationFormCommand(id, file, principal.Identity.GetUserId(), principal.Identity.GetEmployeeId()));
            return result.ToHttpResult();
        })
        .WithSummary("Upload The Signed Member Application Form")
        .WithTags("Members")
        .DisableAntiforgery()
        .RequireAuthorization();

        app.MapPut("members/documents/{id:guid}", async (Guid id, [FromForm] MemberDocumentsFormRequest request, ClaimsPrincipal principal, ISender sender) =>
        {
            if (principal.Identity is null)
            {
                return Results.Forbid();
            }

            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new UpdateMemberDocumentCommand(id, request.Documents, userId));
            return result.ToHttpResult();
        })
        .WithSummary("Update Member KYC Documents")
        .WithTags("Members")
        .DisableAntiforgery()
        .RequireAuthorization();

        app.MapPost("members/{id:guid}/kyc/voter-id", async ( Guid id, VoterIdVerifyBody? body, ClaimsPrincipal principal, ISender sender) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }

            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new VerifyMemberVoterIdCommand(userId, id, body?.EpicNumber));
            return result.ToHttpResult();
        })
        .WithSummary("Verify the member's Voter ID")
        .WithDescription("Verifies the member's voter ID (EPIC) with Cashfree. The number is optional when the member already has a Voter ID document. When it is Valid the Voter ID document is saved as verified with the voter photo as its file. The address is not changed (it comes from the Aadhaar verification). The response has the verification, whether the name matches the member, and what was saved.")
        .WithTags("Members")
        .RequireAuthorization();

        app.MapGet("members/{id:guid}/kyc/voter-id", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetMemberVoterVerificationQuery(id));
            return result.ToHttpResult();
        })
        .WithSummary("Get the member's saved Voter ID verification")
        .WithDescription("The latest Valid Voter ID verification stored for the member (name, relation, age, constituency, part number and the name match), or null when none exists.")
        .WithTags("Members")
        .RequireAuthorization();

        app.MapPost("members/{id:guid}/mobile/otp", async (Guid id, MobileOtpSendBody? body, ClaimsPrincipal principal, ISender sender) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }

            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new SendMemberMobileOtpCommand(userId, id, body?.MobileNo));
            return result.ToHttpResult();
        })
        .WithSummary("Send the mobile verification OTP")
        .WithDescription("Sends a 6 digit OTP by SMS to the member's mobile number (an optional MobileNo in the body first corrects the saved number; valid 10 minutes, a new one can be asked after 30 seconds). Refused when the number is already used by 2 other members or is already verified.")
        .WithTags("Members")
        .RequireAuthorization();

        app.MapPost("members/{id:guid}/mobile/verify", async (Guid id, MobileOtpVerifyBody body, ClaimsPrincipal principal, ISender sender) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }

            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new VerifyMemberMobileOtpCommand(userId, id, body.Otp));
            return result.ToHttpResult();
        })
        .WithSummary("Verify the mobile verification OTP")
        .WithDescription("Checks the OTP. When it is right the member's IsMobileVerified is set. 5 wrong attempts need a new OTP.")
        .WithTags("Members")
        .RequireAuthorization();

        app.MapGet("members/{id:guid}/kyc-status", async (Guid id, ClaimsPrincipal principal, ISender sender) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }

            var result = await sender.Send(new GetMemberKycStatusQuery(id));
            return result.ToHttpResult();
        })
        .WithSummary("Get the member's KYC status")
        .WithDescription("Where the member is in the onboarding: signed application form, personal info, Aadhaar eKYC, Voter ID and bank account. Stage is the first step still to do (ApplicationForm, PersonalInfo, Aadhaar, VoterId, BankAccount) or Completed.")
        .WithTags("Members")
        .RequireAuthorization();

        app.MapPost("members/{id:guid}/kyc/aadhaar/otp", async (Guid id, AadhaarOtpBody body, ClaimsPrincipal principal, ISender sender) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }

            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new SendMemberAadhaarOtpCommand(userId, id, body.AadhaarNumber, body.MobileNo, body.Consent));
            return result.ToHttpResult();
        })
        .WithSummary("Send the Aadhaar eKYC OTP")
        .WithDescription("Needs the member's consent. Sends an OTP to the Aadhaar-linked mobile and returns the reference id for the verify call. MOCK for now: no call to UIDAI, the OTP 123456 is accepted (isMock is true).")
        .WithTags("Members")
        .RequireAuthorization();

        app.MapPost("members/{id:guid}/kyc/aadhaar/verify", async (Guid id, AadhaarVerifyBody body, ClaimsPrincipal principal, ISender sender) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }

            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new VerifyMemberAadhaarOtpCommand(userId, id, body.ReferenceId, body.AadhaarNumber, body.Otp));
            return result.ToHttpResult();
        })
        .WithSummary("Verify the Aadhaar eKYC OTP")
        .WithDescription("Checks the OTP and returns the eKYC details. When verified, the Aadhaar document is saved on the member as verified (number masked to the last 4 digits) and the member is marked Aadhaar verified. MOCK for now: the details come from the member record and the address is not changed.")
        .WithTags("Members")
        .RequireAuthorization();

        app.MapGet("members/{id:guid}/bank-account", async (Guid id, ClaimsPrincipal principal, ISender sender) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }

            var result = await sender.Send(new GetMemberBankAccountQuery(id));
            return result.ToHttpResult();
        })
        .WithSummary("Get the member's bank account")
        .WithDescription("The member's active verified bank account (account number masked), or null when there is none.")
        .WithTags("Members")
        .RequireAuthorization();

        app.MapPost("members/{id:guid}/bank-account/verify", async (Guid id, MemberBankVerifyBody body, ClaimsPrincipal principal, ISender sender) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }

            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new VerifyMemberBankAccountCommand(userId, id, body.AccountNumber, body.Ifsc, body.AccountHolderName, body.AccountType, body.Phone));
            return result.ToHttpResult();
        })
        .WithSummary("Verify the member's bank account (penny drop)")
        .WithDescription("Checks the account with Cashfree Bank Account Verification Sync (Rs 1 credited). Phone defaults to the member's mobile. When the status is Valid the account becomes the member's active bank account and the previous one is deactivated. The response has the verification, Cashfree's name match score, whether the name matches (score 80 or more) and the saved account.")
        .WithTags("Members")
        .RequireAuthorization();

        app.MapPost("members/{id:guid}/bank-account/upi-link", async (Guid id, MemberUpiLinkBody? body, ClaimsPrincipal principal, ISender sender) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }

            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new CreateMemberBankUpiLinkCommand(userId, id, body?.AccountHolderName));
            return result.ToHttpResult();
        })
        .WithSummary("Create a UPI link to verify the member's bank account (reverse penny drop)")
        .WithDescription("Creates a Cashfree reverse penny drop: a UPI link, per-app links (GPay, PhonePe, Paytm, BHIM) and a QR code (base64 PNG). The member pays Rs 1 from their bank app within ExpiresInSeconds (10 minutes); then call the status endpoint. AccountHolderName defaults to the member's name and is matched against the payer's name at the bank.")
        .WithTags("Members")
        .RequireAuthorization();

        app.MapPost("members/{id:guid}/bank-account/upi-link/{verificationId:guid}/status", async (Guid id, Guid verificationId, ClaimsPrincipal principal, ISender sender) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Unauthorized();
            }

            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new CheckMemberBankUpiLinkCommand(userId, id, verificationId));
            return result.ToHttpResult();
        })
        .WithSummary("Check the member's UPI-link bank verification")
        .WithDescription("Reads the reverse penny drop status from Cashfree. Status Pending = not paid yet; Valid = paid, and the account the Rs 1 came from is saved as the member's active bank account (previous one deactivated); Failed = expired or not completed. Same response as bank-account/verify. Safe to call repeatedly.")
        .WithTags("Members")
        .RequireAuthorization();
    }
}