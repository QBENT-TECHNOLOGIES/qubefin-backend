using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Loan.Application.LoanWorkflows.Models;
using QubeFin.Loan.Persistence.Repositories;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;

namespace QubeFin.Loan.Application.LoanWorkflows.Commands;

#region --- COMMAND ---
/// <summary>Creates (LoanWorkflowId empty) or updates a post-wise workflow with its steps and documents.</summary>
public record SaveLoanWorkflowCommand(SaveLoanWorkflowRequest Request) : IRequest<Result<Guid>>;
#endregion

#region --- VALIDATION ---
public class SaveLoanWorkflowCommandValidator : AbstractValidator<SaveLoanWorkflowCommand>
{
    public SaveLoanWorkflowCommandValidator()
    {
        RuleFor(x => x.Request.LoanProductId)
            .NotEmpty().WithMessage("Loan Product Id is required.");

        RuleFor(x => x.Request.LoanWorkflow.PostId)
            .NotEmpty().WithMessage("Post Id is required.");

        RuleFor(x => x.Request.LoanWorkflow.Sequence)
            .GreaterThan(0).WithMessage("Sequence is required.");

        RuleFor(x => x.Request.LoanWorkflow.WorkflowStatus)
            .NotEmpty().WithMessage("Workflow status is required.")
            .MaximumLength(100).WithMessage("Workflow status cannot exceed 100 characters.");

        RuleFor(x => x.Request.LoanWorkflow.PostSteps)
            .NotNull().WithMessage("Steps are required.");

        RuleFor(x => x.Request.LoanWorkflow.PostReverseSteps)
            .NotNull().WithMessage("Reverse steps are required.");

        RuleFor(x => x.Request.LoanWorkflow.PostDocuments)
            .NotNull().WithMessage("Documents are required.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class SaveLoanWorkflowCommandHandler(
    ILoanWorkflowRepository loanWorkflowRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveLoanWorkflowCommand, Result<Guid>>
{
    public async Task<Result<Guid>> Handle(SaveLoanWorkflowCommand command, CancellationToken cancellationToken)
    {
        var productId = command.Request.LoanProductId;
        var model = command.Request.LoanWorkflow;

        if (!await loanWorkflowRepository.LoanProductExistsAsync(productId, cancellationToken))
        {
            return new ValidationError("Loan Product does not exist with the given id.");
        }

        if (!await loanWorkflowRepository.PostExistsAsync(model.PostId, cancellationToken))
        {
            return new ValidationError("Post does not exist with the given id.");
        }

        // Normal and reverse steps both live in Tbl_LoanWorkflowStep; the workflow row's IsReverse
        // flag decides which list is saved.
        var sourceSteps = model.IsReverse ? model.PostReverseSteps : model.PostSteps;
        var selectedSteps = sourceSteps.Where(s => s.IsSelect).DistinctBy(s => s.Id).ToList();
        var selectedDocs = model.PostDocuments.Where(d => d.IsSelect).DistinctBy(d => d.DocumentId).ToList();

        if (!await loanWorkflowRepository.ProductStepsExistAsync(productId, selectedSteps.Select(s => s.Id).ToList(), cancellationToken))
        {
            return new ValidationError("Selected steps must be configured on the loan product first.");
        }

        if (!await loanWorkflowRepository.ApplicationDocumentsExistAsync(selectedDocs.Select(d => d.DocumentId).ToList(), cancellationToken))
        {
            return new ValidationError("One or more selected documents do not exist.");
        }

        TblLoanWorkflow workflow;
        TblLoanWorkflow? existing = null;
        if (model.LoanWorkflowId == Guid.Empty)
        {
            workflow = new TblLoanWorkflow { Id = Guid.NewGuid(), LoanProductId = productId, IsActive = true };
            await loanWorkflowRepository.AddAsync(workflow, cancellationToken);
        }
        else
        {
            existing = await loanWorkflowRepository.GetForUpdateAsync(model.LoanWorkflowId, productId, cancellationToken);
            if (existing is null)
            {
                return new ValidationError("Loan Workflow does not exist with the given id.");
            }
            workflow = existing;
        }

        // A reverse (send-back) stage is its own workflow row but always shares the level of a forward stage.
        if (model.IsReverse &&
            !await loanWorkflowRepository.ForwardStageExistsAtAsync(productId, model.Sequence, model.LoanWorkflowId == Guid.Empty ? null : model.LoanWorkflowId, cancellationToken))
        {
            return new ValidationError($"A reverse stage must share the level of a forward stage. There is no forward stage at level {model.Sequence}.");
        }

        // A lone forward stage that moves to another level takes the reverse stages of its old level with it.
        if (existing is not null && !existing.IsReverse && !model.IsReverse && existing.Sequence != model.Sequence
            && !await loanWorkflowRepository.ForwardStageExistsAtAsync(productId, existing.Sequence, existing.Id, cancellationToken))
        {
            foreach (var reverse in await loanWorkflowRepository.GetReverseStagesAtAsync(productId, existing.Sequence, cancellationToken))
            {
                reverse.Sequence = model.Sequence;
            }
        }

        workflow.PostId = model.PostId;
        workflow.Sequence = model.Sequence;
        workflow.IsReverse = model.IsReverse;
        workflow.IsApprovalAccess = model.IsApprovalAccess;
        workflow.IsAutofill = model.IsAutofill;
        workflow.WorkflowStatus = model.WorkflowStatus!.Trim();

        loanWorkflowRepository.ReplaceChildren(
            workflow,
            selectedSteps.Select(s => new TblLoanWorkflowStep
            {
                Id = Guid.NewGuid(),
                WorkflowId = workflow.Id,
                ApplicationStepId = s.Id,
                IsEditable = s.IsEditable
            }),
            selectedDocs.Select(d => new TblLoanWorkflowDocument
            {
                Id = Guid.NewGuid(),
                WorkflowId = workflow.Id,
                DocumentId = d.DocumentId,
                IsUploadPermission = d.IsUploadPermission,
                IsMandatory = d.IsMandatory
            }));

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok(workflow.Id);
    }
}
#endregion
