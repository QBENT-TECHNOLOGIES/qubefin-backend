using MediatR;
using QubeFin.Core.Endpoint;
using QubeFin.Core.Identity;
using QubeFin.Core.Results;
using QubeFin.Loan.Application.LoanProducts.Commands;
using QubeFin.Loan.Application.LoanProducts.Models;
using QubeFin.Loan.Application.LoanProducts.Queries;
using System.Security.Claims;

namespace QubeFin.Loan.Api.EndPoints;

public class LoanProductEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("loan-products", async (ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetAllLoanProductQuery(), cancellationToken);
            return result.ToHttpResult();
        }).WithSummary("Get all loan products")
          .WithDescription("Retrieves a list of loan products.")
          .WithTags("LoanProducts")
        .RequireAuthorization();

        app.MapPost("loan-products/search", async (
            ISender sender,
            LoanProductSearchParam searchParam,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetLoanProductsBySearchQuery(searchParam), cancellationToken);
            return TypedResults.Ok(result);
        })
        .WithSummary("Search Loan Products by Name, Code, or Category")
        .WithDescription("Retrieves a paginated and filtered list of loan products.")
        .WithTags("LoanProducts")
        .RequireAuthorization();

        app.MapPost("loan-types", async (ISender sender, LoanTypeRequest request, ClaimsPrincipal principal, CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Forbid();
            }
            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new CreateLoanTypeCommand(request.Name, request.Alias, request.IsActive, userId));
            return result.ToHttpResult();
        }).WithSummary("Create a new loan type")
        .WithTags("LoanProducts")
        .RequireAuthorization();

        app.MapGet("loan-types", async (ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetAllLoanTypesQuery(), cancellationToken);
            return TypedResults.Ok(result);
        })
        .WithSummary("Get all active loan types")
        .WithDescription("Retrieves active loan types for category dropdown filter.")
        .WithTags("LoanProducts")
        .RequireAuthorization();

        app.MapGet("loan-products/{id:guid}", async ( Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetLoanProductViewDetailByIdQuery(id), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Get loan product details by Id")
        .WithDescription("Retrieves detailed loan product information including branches and audit info.")
        .WithTags("LoanProducts")
        .RequireAuthorization();

        app.MapGet("loan-products/basic-details/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetLoanProductBasicDetailsQuery(id));
            return result.ToHttpResult();
        })
        .WithSummary("Get Loan Product Basic Details")
        .WithTags("LoanProducts")
        .RequireAuthorization();

        app.MapPost("loan-products", async (
            LoanProductBasicRequest request,
            ClaimsPrincipal principal,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Forbid();
            }

            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new CreateLoanProductCommand(request, userId), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Create Loan Product (Basic Details)")
        .WithTags("LoanProducts")
        .RequireAuthorization();

        app.MapPut("loan-products/basic/{id:guid}", async (
            Guid id,
            LoanProductBasicRequest request,
            ClaimsPrincipal principal,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Forbid();
            }

            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new UpdateLoanProductBasicCommand(id, request, userId), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Update Loan Product Basic Details")
        .WithTags("LoanProducts")
        .RequireAuthorization();

        app.MapGet("loan-products/parameters/{id:guid}", async (Guid id, ISender sender) =>
        {
            var result = await sender.Send(new GetLoanSettingParametersQuery(id));
            return result.ToHttpResult();
        })
        .WithSummary("Get Loan Product Parameters")
        .WithTags("LoanProducts")
        .RequireAuthorization();

        app.MapPut("loan-products/parameters/{id:guid}", async (
            Guid id,
            UpdateLoanSettingParametersRequest request,
            ClaimsPrincipal principal,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Forbid();
            }

            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(
                new UpdateLoanSettingParametersCommand(id, request.Parameters, userId),
                cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Update Loan Product Parameters")
        .WithTags("LoanProducts")
        .RequireAuthorization();
        app.MapGet("loan-products/{id:guid}/ledger-mapping", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetLoanLedgerMappingQuery(id), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Get Loan Product Ledger Mapping")
        .WithDescription("Returns the general ledgers the product posts to, each with its account group for the dropdowns.")
        .WithTags("LoanProducts")
        .RequireAuthorization();

        app.MapPut("loan-products/{id:guid}/ledger-mapping", async (
            Guid id,
            LoanLedgerMappingModel request,
            ClaimsPrincipal principal,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Forbid();
            }

            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new SaveLoanLedgerMappingCommand(id, request, userId), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Save Loan Product Ledger Mapping")
        .WithTags("LoanProducts")
        .RequireAuthorization();
        app.MapGet("loan-products/{id:guid}/rules", async (Guid id, ISender sender, CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetLoanProductRulesQuery(id), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Get Loan Product Rules")
        .WithDescription("Returns the repayment, collection and eligibility rules of the product.")
        .WithTags("LoanProducts")
        .RequireAuthorization();

        app.MapPut("loan-products/{id:guid}/rules", async (
            Guid id,
            LoanProductRulesModel request,
            ClaimsPrincipal principal,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Forbid();
            }

            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new SaveLoanProductRulesCommand(id, request, userId), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Save Loan Product Rules")
        .WithTags("LoanProducts")
        .RequireAuthorization();

        app.MapGet("loan-products/{id:guid}/credit-assessment", async (
            Guid id,
            bool? defaults,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            var result = await sender.Send(new GetLoanCreditAssessmentQuery(id, defaults ?? false), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Get Loan Product Credit Assessment")
        .WithDescription("Returns the assessment parameters (R/O/N), risk score answers with points, and the loan ceiling by risk grade. " +
                         "A product with nothing saved gets the policy defaults (isDefault = true); defaults=true forces them.")
        .WithTags("LoanProducts")
        .RequireAuthorization();

        app.MapPut("loan-products/{id:guid}/credit-assessment", async (
            Guid id,
            LoanCreditAssessmentRequest request,
            ClaimsPrincipal principal,
            ISender sender,
            CancellationToken cancellationToken) =>
        {
            if (principal.Identity is null || !principal.Identity.IsAuthenticated)
            {
                return Results.Forbid();
            }

            var userId = principal.Identity.GetUserId();
            var result = await sender.Send(new SaveLoanCreditAssessmentCommand(id, request, userId), cancellationToken);
            return result.ToHttpResult();
        })
        .WithSummary("Save Loan Product Credit Assessment")
        .WithTags("LoanProducts")
        .RequireAuthorization();
    }
}
