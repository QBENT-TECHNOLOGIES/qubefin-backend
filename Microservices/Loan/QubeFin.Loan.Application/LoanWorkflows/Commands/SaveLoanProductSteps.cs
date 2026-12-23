using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Loan.Application.LoanWorkflows.Models;
using QubeFin.Loan.Persistence.Repositories;
using QubeFin.Persistence;

namespace QubeFin.Loan.Application.LoanWorkflows.Commands;

#region --- COMMAND ---
public record SaveLoanProductStepsCommand(LoanProductStepModel Request) : IRequest<Result<string>>;
#endregion

#region --- VALIDATION ---
public class SaveLoanProductStepsCommandValidator : AbstractValidator<SaveLoanProductStepsCommand>
{
    public SaveLoanProductStepsCommandValidator()
    {
        RuleFor(x => x.Request.LoanProductId)
            .NotEmpty().WithMessage("Loan Product Id is required.");

        RuleFor(x => x.Request.ApplicationSteps)
            .NotNull().WithMessage("Application steps are required.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class SaveLoanProductStepsCommandHandler(
    ILoanWorkflowRepository loanWorkflowRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveLoanProductStepsCommand, Result<string>>
{
    public async Task<Result<string>> Handle(SaveLoanProductStepsCommand command, CancellationToken cancellationToken)
    {
        var productId = command.Request.LoanProductId;

        if (!await loanWorkflowRepository.LoanProductExistsAsync(productId, cancellationToken))
        {
            return new ValidationError("Loan Product does not exist with the given id.");
        }

        var selectedStepIds = command.Request.ApplicationSteps
            .Where(s => s.IsSelect)
            .Select(s => s.Id)
            .Distinct()
            .ToList();

        if (!await loanWorkflowRepository.ApplicationStepsExistAsync(selectedStepIds, cancellationToken))
        {
            return new ValidationError("One or more selected application steps do not exist.");
        }

        await loanWorkflowRepository.SetProductStepsAsync(productId, selectedStepIds, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok("Loan product application steps saved successfully.");
    }
}
#endregion
