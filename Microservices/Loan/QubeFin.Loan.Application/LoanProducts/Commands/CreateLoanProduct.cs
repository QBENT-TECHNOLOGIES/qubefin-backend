using System.Globalization;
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
public record CreateLoanProductCommand(
    LoanProductBasicRequest Request,
    Guid UserId
) : IRequest<Result<CreateLoanProductResponse>>;
#endregion

#region --- VALIDATION ---
public class CreateLoanProductCommandValidator : AbstractValidator<CreateLoanProductCommand>
{
    public CreateLoanProductCommandValidator()
    {
        RuleFor(x => x.Request.Name)
            .NotEmpty().WithMessage("Product Name is required.")
            .MaximumLength(50).WithMessage("Product Name cannot exceed 50 characters.");

        RuleFor(x => x.Request.Alias)
            .NotEmpty().WithMessage("Alias is required.")
            .MaximumLength(20).WithMessage("Alias cannot exceed 20 characters.");

        RuleFor(x => x.Request.LoanTypeId)
            .NotEmpty().WithMessage("Category is required.");

        RuleFor(x => x.Request.RepaymentFrequency)
            .NotEmpty().WithMessage("Repayment Frequency is required.")
            .Must(v => v?.Trim().ToUpperInvariant() is "W" or "B" or "M")
            .WithMessage("Repayment Frequency must be W (Weekly), B (Fortnightly), or M (Monthly).");

        RuleFor(x => x.Request.HolidayAdjustmentType)
            .NotEmpty().WithMessage("Holiday Adjustment Type is required.")
            .Must(v => v?.Trim().ToUpperInvariant() is "PWD" or "NWD")
            .WithMessage("Holiday Adjustment Type must be PWD or NWD.");

        RuleFor(x => x.Request.OrgUnitIds)
            .NotEmpty().WithMessage("Please select at least one branch.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class CreateLoanProductCommandHandler(
    ILoanProductRepository loanProductRepository,
    IUnitOfWork unitOfWork,
    QubeFinDataContext context)
    : IRequestHandler<CreateLoanProductCommand, Result<CreateLoanProductResponse>>
{
    public async Task<Result<CreateLoanProductResponse>> Handle(
        CreateLoanProductCommand command,
        CancellationToken cancellationToken)
    {
        var req = command.Request;

        if (await loanProductRepository.ExistsByNameAsync(null, req.Name))
        {
            return new ValidationError($"Product Name '{req.Name.Trim()}' already exists.");
        }

        var loanType = await context.TblLoanTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(lt => lt.Id == req.LoanTypeId, cancellationToken);

        if (loanType is null)
        {
            return new ValidationError("Selected category does not exist.");
        }

        var now = DateTime.Now;
        var productAlias = req.Alias.Trim().ToUpperInvariant();
        var loanTypeAlias = (loanType.Alias ?? string.Empty).Trim().ToUpperInvariant();
        var currentMonthCode = now.ToString("MM", CultureInfo.InvariantCulture);
        var currentYear = now.ToString("yyyy", CultureInfo.InvariantCulture);

        var productCode = $"{productAlias}/{loanTypeAlias}/{currentMonthCode}/{currentYear}";

        if (await loanProductRepository.ExistsByProductCodeAsync(null, productCode))
        {
            return new ValidationError($"Generated Product Code '{productCode}' already exists.");
        }

        var productId = Guid.NewGuid();
        var distinctOrgUnitIds = req.OrgUnitIds
            .Where(id => id != Guid.Empty)
            .Distinct()
            .ToList();

        var product = LoanProduct.Create(
            productId,
            req.Name.Trim(),
            productAlias,
            productCode,
            req.LoanTypeId,
            req.RepaymentFrequency.Trim().ToUpperInvariant(),
            req.HolidayAdjustmentType.Trim().ToUpperInvariant(),
            req.IsActive,
            command.UserId
        );

        await loanProductRepository.AddAsync(product);

        foreach (var orgUnitId in distinctOrgUnitIds)
        {
            context.TblLoanProductBranches.Add(new TblLoanProductBranch
            {
                Id = Guid.NewGuid(),
                LoanProductId = productId,
                OrganizationUnitId = orgUnitId
            });
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok(new CreateLoanProductResponse(
            productId,
            productCode,
            $"Loan Product '{product.Name}' created successfully."
        ));
    }
}
#endregion