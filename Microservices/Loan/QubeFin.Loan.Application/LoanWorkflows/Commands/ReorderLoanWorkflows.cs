using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Loan.Application.LoanWorkflows.Models;
using QubeFin.Loan.Persistence.Repositories;
using QubeFin.Persistence;

namespace QubeFin.Loan.Application.LoanWorkflows.Commands;

#region --- COMMAND ---
/// <summary>Sets the level (sequence) of workflow stages of a product in one transaction.
/// Stages that are not listed keep their level.</summary>
public record ReorderLoanWorkflowsCommand(ReorderLoanWorkflowsRequest Request) : IRequest<Result<string>>;
#endregion

#region --- VALIDATION ---
public class ReorderLoanWorkflowsCommandValidator : AbstractValidator<ReorderLoanWorkflowsCommand>
{
    public ReorderLoanWorkflowsCommandValidator()
    {
        RuleFor(x => x.Request.LoanProductId).NotEmpty().WithMessage("Loan Product Id is required.");
        RuleFor(x => x.Request.Items).NotEmpty().WithMessage("At least one workflow is required.");
        RuleForEach(x => x.Request.Items).ChildRules(item =>
        {
            item.RuleFor(i => i.LoanWorkflowId).NotEmpty().WithMessage("Loan Workflow Id is required.");
            item.RuleFor(i => i.Sequence).GreaterThan(0).WithMessage("Sequence must be greater than zero.");
        });
    }
}
#endregion

#region --- HANDLER ---
internal sealed class ReorderLoanWorkflowsCommandHandler(
    ILoanWorkflowRepository loanWorkflowRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ReorderLoanWorkflowsCommand, Result<string>>
{
    public async Task<Result<string>> Handle(ReorderLoanWorkflowsCommand command, CancellationToken cancellationToken)
    {
        var productId = command.Request.LoanProductId;
        var workflows = await loanWorkflowRepository.GetTrackedByProductAsync(productId, cancellationToken);
        var byId = workflows.ToDictionary(w => w.Id);

        foreach (var item in command.Request.Items)
        {
            if (!byId.TryGetValue(item.LoanWorkflowId, out var workflow))
            {
                return new ValidationError("One or more workflows do not belong to the loan product.");
            }
            workflow.Sequence = item.Sequence;
        }

        // After the change every reverse stage must still share the level of a forward stage.
        var forwardLevels = workflows.Where(w => !w.IsReverse).Select(w => w.Sequence).ToHashSet();
        var orphan = workflows.FirstOrDefault(w => w.IsReverse && !forwardLevels.Contains(w.Sequence));
        if (orphan is not null)
        {
            return new ValidationError($"A reverse stage must share the level of a forward stage. There is no forward stage at level {orphan.Sequence}.");
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Ok("Workflow order saved successfully.");
    }
}
#endregion
