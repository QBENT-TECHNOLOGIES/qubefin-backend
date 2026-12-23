using MediatR;
using QubeFin.Core.Endpoint;
using QubeFin.Core.Results;
using QubeFin.Loan.Application.LoanWorkflows.Commands;
using QubeFin.Loan.Application.LoanWorkflows.Models;
using QubeFin.Loan.Application.LoanWorkflows.Queries;

namespace QubeFin.Loan.Api.EndPoints;

public class LoanWorkflowEndpoints : IEndpoint
{
    private const string Tag = "LoanWorkflow";

    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        // ---- Loan product application steps ----
        app.MapGet("loan-products/{loanProductId:guid}/application-steps", async (
            Guid loanProductId, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetLoanProductStepsQuery(loanProductId), ct);
            return result.ToHttpResult();
        })
        .WithSummary("Get application steps of a loan product")
        .WithDescription("Returns all application steps flagged with the ones selected for the loan product.")
        .WithTags(Tag)
        .RequireAuthorization();

        app.MapPut("loan-products/{loanProductId:guid}/application-steps", async (
            Guid loanProductId, LoanProductStepModel request, ISender sender, CancellationToken ct) =>
        {
            request.LoanProductId = loanProductId;
            var result = await sender.Send(new SaveLoanProductStepsCommand(request), ct);
            return result.ToHttpResult();
        })
        .WithSummary("Save application steps of a loan product")
        .WithTags(Tag)
        .RequireAuthorization();

        // ---- Workflows (static segments first; they never clash with {workflowId:guid}) ----
        app.MapGet("loan-products/{loanProductId:guid}/workflows", async (
            Guid loanProductId, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetLoanWorkflowsByProductQuery(loanProductId), ct);
            return result.ToHttpResult();
        })
        .WithSummary("Get workflows of a loan product")
        .WithTags(Tag)
        .RequireAuthorization();

        app.MapGet("loan-products/{loanProductId:guid}/workflows/steps", async (
            Guid loanProductId, Guid? workflowId, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetLoanWorkflowStepsQuery(workflowId ?? Guid.Empty, loanProductId), ct);
            return result.ToHttpResult();
        })
        .WithSummary("Get workflow steps of a loan product")
        .WithDescription("Product steps flagged with the ones selected for the workflow. Omit workflowId for a workflow that is not saved yet.")
        .WithTags(Tag)
        .RequireAuthorization();

        app.MapGet("loan-products/{loanProductId:guid}/workflows/documents", async (
            Guid loanProductId, Guid? workflowId, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetLoanWorkflowDocumentsQuery(workflowId ?? Guid.Empty), ct);
            return result.ToHttpResult();
        })
        .WithSummary("Get workflow documents of a loan product")
        .WithDescription("All documents flagged with the ones selected for the workflow. Omit workflowId for a workflow that is not saved yet.")
        .WithTags(Tag)
        .RequireAuthorization();

        app.MapGet("loan-products/{loanProductId:guid}/workflows/{workflowId:guid}", async (
            Guid loanProductId, Guid workflowId, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetLoanWorkflowByIdQuery(workflowId), ct);
            return result.ToHttpResult();
        })
        .WithSummary("Get loan workflow by id")
        .WithTags(Tag)
        .RequireAuthorization();

        app.MapPost("loan-products/{loanProductId:guid}/workflows", async (
            Guid loanProductId, LoanWorkflowModel workflow, ISender sender, CancellationToken ct) =>
        {
            workflow.LoanWorkflowId = Guid.Empty;
            var result = await sender.Send(
                new SaveLoanWorkflowCommand(new SaveLoanWorkflowRequest { LoanProductId = loanProductId, LoanWorkflow = workflow }), ct);
            return result.ToHttpResult();
        })
        .WithSummary("Create a post-wise loan workflow")
        .WithDescription("Returns the new workflow id.")
        .WithTags(Tag)
        .RequireAuthorization();

        app.MapPut("loan-products/{loanProductId:guid}/workflows/{workflowId:guid}", async (
            Guid loanProductId, Guid workflowId, LoanWorkflowModel workflow, ISender sender, CancellationToken ct) =>
        {
            workflow.LoanWorkflowId = workflowId;
            var result = await sender.Send(
                new SaveLoanWorkflowCommand(new SaveLoanWorkflowRequest { LoanProductId = loanProductId, LoanWorkflow = workflow }), ct);
            return result.ToHttpResult();
        })
        .WithSummary("Update a post-wise loan workflow")
        .WithTags(Tag)
        .RequireAuthorization();

        app.MapPut("loan-products/{loanProductId:guid}/workflows/reorder", async (
            Guid loanProductId, List<ReorderLoanWorkflowItem> items, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(
                new ReorderLoanWorkflowsCommand(new ReorderLoanWorkflowsRequest { LoanProductId = loanProductId, Items = items }), ct);
            return result.ToHttpResult();
        })
        .WithSummary("Reorder workflow stages")
        .WithDescription("Sets the level of the given stages in one transaction. A reverse stage must always share the level of a forward stage.")
        .WithTags(Tag)
        .RequireAuthorization();

        app.MapDelete("loan-products/{loanProductId:guid}/workflows/{workflowId:guid}", async (
            Guid loanProductId, Guid workflowId, ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new DeleteLoanWorkflowCommand(loanProductId, workflowId), ct);
            return result.ToHttpResult();
        })
        .WithSummary("Delete a workflow stage")
        .WithTags(Tag)
        .RequireAuthorization();

        // ---- Documents master ----
        app.MapGet("application-documents", async (ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetAllLoanApplicationDocumentsQuery(), ct);
            return result.ToHttpResult();
        })
        .WithSummary("Get all loan application documents")
        .WithTags(Tag)
        .RequireAuthorization();
    }
}
