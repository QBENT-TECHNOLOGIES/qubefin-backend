using FluentResults;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using QubeFin.Core.Results;
using QubeFin.Loan.Application.LoanProducts.Models;
using QubeFin.Loan.Persistence.Repositories;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;
using QubeFin.Persistence.Models.Loan;

namespace QubeFin.Loan.Application.LoanProducts.Commands;

#region --- COMMAND ---
public record UpdateLoanProductBasicCommand(
    Guid Id,
    LoanProductBasicRequest Request,
    Guid UserId
) : IRequest<Result<string>>;
#endregion

#region --- VALIDATION ---
public class UpdateLoanProductBasicCommandValidator : AbstractValidator<UpdateLoanProductBasicCommand>
{
    public UpdateLoanProductBasicCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Loan Product Id is required.");

        RuleFor(x => x.Request.Name)
            .NotEmpty().WithMessage("Product Name is required.")
            .MaximumLength(100);

        RuleFor(x => x.Request.Alias)
            .NotEmpty().WithMessage("Alias is required.")
            .MaximumLength(20);

        RuleFor(x => x.Request.LoanTypeId)
            .NotEmpty().WithMessage("Category is required.");

        RuleFor(x => x.Request.OrgUnitIds)
            .NotEmpty().WithMessage("Please select at least one branch.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class UpdateLoanProductBasicCommandHandler(
    ILoanProductRepository loanProductRepository,
    IUnitOfWork unitOfWork,
    QubeFinDataContext context)
    : IRequestHandler<UpdateLoanProductBasicCommand, Result<string>>
{
    public async Task<Result<string>> Handle(
        UpdateLoanProductBasicCommand command,
        CancellationToken cancellationToken)
    {
        var req = command.Request;

        var existingProduct = await loanProductRepository.GetByIdAsync(command.Id);
        if (existingProduct is null)
        {
            return new ValidationError("Loan Product does not exist with the given id.");
        }

        if (await loanProductRepository.ExistsByNameAsync(command.Id, req.Name))
        {
            return new ValidationError($"Product Name '{req.Name.Trim()}' already exists.");
        }

        existingProduct.UpdateBasicInfo(
             req.Name.Trim(),
             req.Alias.Trim(),
             existingProduct.ProductCode,
             req.LoanTypeId,
             req.IsActive,
             command.UserId
         );

        await loanProductRepository.UpdateBasicAsync(existingProduct);

        var incomingOrgUnitIds = req.OrgUnitIds
            .Where(id => id != Guid.Empty)
            .ToHashSet();

        var existingBranches = await context.TblLoanProductBranches
            .Where(b => b.LoanProductId == command.Id)
            .ToListAsync(cancellationToken);

        var toRemove = existingBranches
            .Where(b => !incomingOrgUnitIds.Contains(b.OrganizationUnitId))
            .ToList();

        if (toRemove.Count > 0)
        {
            context.TblLoanProductBranches.RemoveRange(toRemove);
        }

        var existingOrgUnitIds = existingBranches.Select(b => b.OrganizationUnitId).ToHashSet();
        var toAdd = incomingOrgUnitIds
            .Where(id => !existingOrgUnitIds.Contains(id))
            .Select(orgUnitId => new TblLoanProductBranch
            {
                Id = Guid.NewGuid(),
                LoanProductId = command.Id,
                OrganizationUnitId = orgUnitId
            })
            .ToList();

        if (toAdd.Count > 0)
        {
            context.TblLoanProductBranches.AddRange(toAdd);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok($"Loan Product '{existingProduct.Name}' basic details updated successfully.");
    }
}
#endregion