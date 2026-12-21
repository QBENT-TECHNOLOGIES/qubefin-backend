using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Loan.Persistence.Repositories;
using QubeFin.Persistence;

namespace QubeFin.Loan.Application.LoanWorkflows.Commands;

#region --- COMMAND ---
/// <summary>Deletes a workflow stage (forward or reverse) of a loan product; a stage used by applications is deactivated instead.</summary>
public record DeleteLoanWorkflowCommand(Guid LoanProductId, Guid LoanWorkflowId) : IRequest<Result<string>>;
#endregion

#region --- VALIDATION ---
public class DeleteLoanWorkflowCommandValidator : AbstractValidator<DeleteLoanWorkflowCommand>
{
    public DeleteLoanWorkflowCommandValidator()
    {
        RuleFor(x => x.LoanProductId).NotEmpty().WithMessage("Loan Product Id is required.");
        RuleFor(x => x.LoanWorkflowId).NotEmpty().WithMessage("Loan Workflow Id is required.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class DeleteLoanWorkflowCommandHandler(
    ILoanWorkflowRepository loanWorkflowRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteLoanWorkflowCommand, Result<string>>
{
    public async Task<Result<string>> Handle(DeleteLoanWorkflowCommand command, CancellationToken cancellationToken)
    {
        var workflow = await loanWorkflowRepository.GetForUpdateAsync(command.LoanWorkflowId, command.LoanProductId, cancellationToken);
        if (workflow is null)
        {
            return new ValidationError("Loan Workflow does not exist with the given id.");
        }

        // The last forward stage of a level cannot go while reverse stages still hang on that level.
        if (!workflow.IsReverse
            && !await loanWorkflowRepository.ForwardStageExistsAtAsync(command.LoanProductId, workflow.Sequence, workflow.Id, cancellationToken)
            && (await loanWorkflowRepository.GetReverseStagesAtAsync(command.LoanProductId, workflow.Sequence, cancellationToken)).Count > 0)
        {
            return new ValidationError("Delete the reverse stages of this level first; a reverse stage needs a forward stage at its level.");
        }

        // A stage that loan applications already point to is only switched off, so their history stays intact.
        // An unused stage is removed from the database together with its steps and documents.
        if (await loanWorkflowRepository.IsUsedByApplicationsAsync(workflow.Id, cancellationToken))
        {
            workflow.IsActive = false;
            await unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Ok("Stage is used by loan applications, so it was deactivated instead of deleted.");
        }

        loanWorkflowRepository.Remove(workflow);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok("Workflow stage deleted successfully.");
    }
}
#endregion
