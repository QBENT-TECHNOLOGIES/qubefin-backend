using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Loan.Application.LoanApplications.Models;
using QubeFin.Loan.Persistence.Repositories;
using QubeFin.Persistence;
using QubeFin.Persistence.Entities;

namespace QubeFin.Loan.Application.LoanApplications.Commands;

#region --- COMMAND ---
// Step 4 of Business Sourcing. The first save creates the loan application (WGLA/yy/000001); later saves change it until it is submitted.
// The rate, limits and fees come from the product's parameters for the chosen tenure, never from the caller.
public record SaveLoanRequirementCommand(Guid UserId, LoanRequirementRequest Request) : IRequest<Result<LoanRequirementResponse>>;
#endregion

#region --- VALIDATION ---
public class SaveLoanRequirementCommandValidator : AbstractValidator<SaveLoanRequirementCommand>
{
    public SaveLoanRequirementCommandValidator()
    {
        RuleFor(v => v.UserId).NotEmpty().WithMessage("User Id is required.");
        RuleFor(v => v.Request).NotNull().WithMessage("Request is required.");
        When(v => v.Request is not null, () =>
        {
            RuleFor(v => v.Request.MemberId).NotEmpty().WithMessage("Member Id is required.");
            RuleFor(v => v.Request.LoanProductId).NotEmpty().WithMessage("Loan product is required.");
            RuleFor(v => v.Request.LoanPurposeId).NotEmpty().WithMessage("Loan purpose is required.");
            RuleFor(v => v.Request.LoanAmount).GreaterThan(0).WithMessage("Loan amount must be more than 0.");
            RuleFor(v => v.Request.TenureMonths).GreaterThan(0).WithMessage("Tenure is required.");
        });
    }
}
#endregion

#region --- HANDLER ---
internal sealed class SaveLoanRequirementCommandHandler(ILoanApplicationRepository repository, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveLoanRequirementCommand, Result<LoanRequirementResponse>>
{
    public async Task<Result<LoanRequirementResponse>> Handle(SaveLoanRequirementCommand command, CancellationToken cancellationToken)
    {
        var r = command.Request;
        var today = DateOnly.FromDateTime(DateTime.Now);

        var member = await repository.GetMemberContextAsync(r.MemberId, cancellationToken);
        if (member is null) return new RecordNotFoundError("Member not found, or the member has no group or branch.");

        if (!await repository.IsProductActiveAsync(r.LoanProductId, cancellationToken))
            return new ValidationError("The loan product is not available.");
        if (r.LoanSubPurposeId is { } sub && !await repository.IsSubPurposeOfAsync(sub, r.LoanPurposeId, cancellationToken))
            return new ValidationError("The sub purpose does not belong to the loan purpose.");

        var term = await repository.GetParameterAsync(r.LoanProductId, r.TenureMonths, today, cancellationToken);
        if (term is null) return new ValidationError("The product has no active parameters for this tenure.");
        if (r.LoanAmount < term.MinLoanAmount || r.LoanAmount > term.MaxLoanAmount)
            return new ValidationError($"Loan amount must be between {term.MinLoanAmount:0.##} and {term.MaxLoanAmount:0.##}.");

        var application = await repository.GetLatestForUpdateAsync(r.MemberId, cancellationToken);
        if (application is not null && await repository.IsSubmittedAsync(application.Id, cancellationToken))
            return new ValidationError("The application is submitted and cannot be changed.");

        var now = DateTime.Now;
        if (application is null)
        {
            application = new TblLoanApplication
            {
                Id = Guid.NewGuid(),
                ApplicationNo = await repository.NextApplicationNoAsync(today, cancellationToken),
                ApplicationDate = today,
                BorrowerId = member.MemberId,
                GroupId = member.GroupId,
                DesignationId = member.DesignationId,
                OrganizationUnitId = member.OrganizationUnitId,
                CreatedBy = command.UserId,
                CreatedOn = now
            };
            await repository.AddAsync(application, cancellationToken);
        }
        else
        {
            application.LastModifiedBy = command.UserId;
            application.LastModifiedOn = now;
        }

        var processingFee = Round(r.LoanAmount * (term.ProcessingFeePercent ?? 0) / 100);
        var cgst = Round(processingFee * (term.ProcessingFeeCgstpercent ?? 0) / 100);
        var sgst = Round(processingFee * (term.ProcessingFeeSgstpercent ?? 0) / 100);
        var igst = Round(processingFee * (term.ProcessingFeeIgstpercent ?? 0) / 100);

        application.LoanProductId = r.LoanProductId;
        application.LoanPurposeId = r.LoanPurposeId;
        application.LoanSubPurposeId = r.LoanSubPurposeId;
        application.ApplicationAmount = r.LoanAmount;
        application.ApprovedInterestRate = term.DefaultInterestRate;
        application.ApprovedInstallmentPeriod = r.TenureMonths;
        application.ProcessingFeePercent = term.ProcessingFeePercent;
        application.ProcessingFeeAmount = processingFee;
        application.ProcessingFeeCgstpercent = term.ProcessingFeeCgstpercent;
        application.ProcessingFeeCgstamount = cgst;
        application.ProcessingFeeSgstpercent = term.ProcessingFeeSgstpercent;
        application.ProcessingFeeSgstamount = sgst;
        application.ProcessingFeeIgstpercent = term.ProcessingFeeIgstpercent;
        application.ProcessingFeeIgstamount = igst;
        application.DocumentCharge = term.DocumentationCharge;
        application.TotalCharges = processingFee + cgst + sgst + igst + (term.DocumentationCharge ?? 0);
        application.ProposedEmi = Emi(r.LoanAmount, term.DefaultInterestRate, r.TenureMonths);

        await unitOfWork.SaveChangesAsync(cancellationToken);

        var saved = await repository.GetRequirementAsync(r.MemberId, cancellationToken);
        return Result.Ok(LoanRequirementMapper.Map(saved!));
    }

    private static decimal Round(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero);

    // Monthly instalment on a reducing balance
    private static decimal Emi(decimal principal, decimal annualRate, int months)
    {
        var rate = annualRate / 12 / 100;
        if (rate == 0) return Round(principal / months);
        var factor = (decimal)Math.Pow(1 + (double)rate, months);
        return Round(principal * rate * factor / (factor - 1));
    }
}

internal static class LoanRequirementMapper
{
    public static LoanRequirementResponse Map(LoanRequirementRow row) => new(
        row.ApplicationId, row.ApplicationNo, row.MemberId, row.LoanTypeId, row.LoanProductId, row.LoanProductName,
        row.LoanPurposeId, row.LoanPurposeName, row.LoanSubPurposeId, row.LoanSubPurposeName,
        row.LoanAmount, row.InterestRate, row.TenureMonths, row.ProposedEmi, row.ProcessingFeeAmount, row.TotalCharges, row.IsSubmitted);
}
#endregion
