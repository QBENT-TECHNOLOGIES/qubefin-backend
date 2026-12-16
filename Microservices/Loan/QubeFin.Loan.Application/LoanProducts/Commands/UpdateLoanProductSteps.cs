using FluentResults;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using QubeFin.Core.Results;
using QubeFin.Loan.Application.LoanProducts.Models;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;

namespace QubeFin.Loan.Application.LoanProducts.Commands;

#region --- COMMAND ---
public record UpdateLoanProductStepsCommand(
    Guid LoanProductId,
    List<Guid> ApplicationStepIds,
    Guid UserId
) : IRequest<Result<string>>;
#endregion

#region --- VALIDATION ---
public class UpdateLoanProductStepsCommandValidator
    : AbstractValidator<UpdateLoanProductStepsCommand>
{
    public UpdateLoanProductStepsCommandValidator()
    {
        RuleFor(x => x.LoanProductId)
            .NotEmpty().WithMessage("Loan Product Id is required.");

        RuleFor(x => x.ApplicationStepIds)
            .NotNull()
            .NotEmpty().WithMessage("Please select at least one step.");

        RuleForEach(x => x.ApplicationStepIds)
            .NotEmpty().WithMessage("Invalid Application Step Id.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class UpdateLoanProductStepsCommandHandler(
    QubeFinDataContext context,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateLoanProductStepsCommand, Result<string>>
{
    public async Task<Result<string>> Handle(
        UpdateLoanProductStepsCommand command,
        CancellationToken cancellationToken)
    {
        var product = await context.TblLoanProducts
            .FirstOrDefaultAsync(p => p.Id == command.LoanProductId, cancellationToken);

        if (product is null)
        {
            return new ValidationError("Loan Product does not exist with the given id.");
        }

        var distinctStepIds = command.ApplicationStepIds
            .Where(id => id != Guid.Empty)
            .Distinct()
            .ToList();

        if (distinctStepIds.Count == 0)
        {
            return new ValidationError("Please select at least one step.");
        }

        var validStepCount = await context.TblApplicationSteps
            .AsNoTracking()
            .CountAsync(s => distinctStepIds.Contains(s.Id), cancellationToken);

        if (validStepCount != distinctStepIds.Count)
        {
            return new ValidationError("One or more selected application steps do not exist.");
        }

        var existingSteps = await context.TblLoanProductSteps
            .Where(s => s.LoanProductId == command.LoanProductId)
            .ToListAsync(cancellationToken);

        if (existingSteps.Count > 0)
        {
            context.TblLoanProductSteps.RemoveRange(existingSteps);
        }

        var newSteps = distinctStepIds
            .Select(stepId => new TblLoanProductStep
            {
                Id = Guid.NewGuid(),
                LoanProductId = command.LoanProductId,
                ApplicationStepId = stepId
            })
            .ToList();

        await context.TblLoanProductSteps.AddRangeAsync(newSteps, cancellationToken);

        product.LastModifiedBy = command.UserId;
        product.LastModifiedOn = DateTime.UtcNow;

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok($"Product steps saved successfully for '{product.Name}'.");
    }
}
#endregion