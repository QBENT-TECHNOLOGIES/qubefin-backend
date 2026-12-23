using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Loan.Application.LoanProducts.Models;
using QubeFin.Loan.Persistence.Repositories;
using QubeFin.Persistence;

namespace QubeFin.Loan.Application.LoanProducts.Commands;

#region --- COMMAND ---
public record SaveLoanProductRulesCommand(Guid LoanProductId, LoanProductRulesModel Request, Guid UserId)
    : IRequest<Result<string>>;
#endregion

#region --- VALIDATION ---
public class SaveLoanProductRulesCommandValidator : AbstractValidator<SaveLoanProductRulesCommand>
{
    public SaveLoanProductRulesCommandValidator()
    {
        RuleFor(x => x.LoanProductId).NotEmpty().WithMessage("Loan Product Id is required.");

        RuleFor(x => x.Request.Methodology)
            .NotEmpty().WithMessage("Methodology is required.")
            .MaximumLength(50).WithMessage("Methodology cannot exceed 50 characters.");

        RuleFor(x => x.Request.MoratoriumPeriodInMonth)
            .InclusiveBetween(0, 120).WithMessage("Moratorium period must be between 0 and 120 months.");

        RuleFor(x => x.Request.MinApplicantAge)
            .InclusiveBetween(1, 120).WithMessage("Minimum applicant age must be between 1 and 120.");
        RuleFor(x => x.Request.MaxApplicantAge)
            .InclusiveBetween(1, 120).WithMessage("Maximum applicant age must be between 1 and 120.")
            .GreaterThanOrEqualTo(x => x.Request.MinApplicantAge)
            .WithMessage("Maximum applicant age cannot be less than the minimum age.");

        RuleFor(x => x.Request.MinCoApplicantAge)
            .InclusiveBetween(0, 120).WithMessage("Minimum co-applicant age must be between 0 and 120.");
        RuleFor(x => x.Request.MaxCoApplicantAge)
            .InclusiveBetween(0, 120).WithMessage("Maximum co-applicant age must be between 0 and 120.")
            .GreaterThanOrEqualTo(x => x.Request.MinCoApplicantAge)
            .WithMessage("Maximum co-applicant age cannot be less than the minimum age.");

        RuleFor(x => x.Request.ResidenceType)
            .MaximumLength(50).WithMessage("Residence type cannot exceed 50 characters.");

        RuleFor(x => x.Request.MinResidencePeriodInMonth)
            .GreaterThanOrEqualTo(0).When(x => x.Request.MinResidencePeriodInMonth.HasValue)
            .WithMessage("Minimum residence period cannot be negative.");
        RuleFor(x => x.Request.MinBusinessExperienceInMonth)
            .GreaterThanOrEqualTo(0).When(x => x.Request.MinBusinessExperienceInMonth.HasValue)
            .WithMessage("Minimum business experience cannot be negative.");
        RuleFor(x => x.Request.MaxDistanceFromBranch)
            .GreaterThanOrEqualTo(0).When(x => x.Request.MaxDistanceFromBranch.HasValue)
            .WithMessage("Maximum distance from branch cannot be negative.");

        RuleFor(x => x.Request.MaxHouseholdIncome)
            .GreaterThanOrEqualTo(0).When(x => x.Request.MaxHouseholdIncome.HasValue)
            .WithMessage("Maximum household income cannot be negative.");
        RuleFor(x => x.Request.MaxHouseholdIndebtedness)
            .GreaterThanOrEqualTo(0).When(x => x.Request.MaxHouseholdIndebtedness.HasValue)
            .WithMessage("Maximum household indebtedness cannot be negative.");
        RuleFor(x => x.Request.MaxFoirPercent)
            .InclusiveBetween(0, 100).When(x => x.Request.MaxFoirPercent.HasValue)
            .WithMessage("Maximum FOIR must be between 0 and 100 percent.");
        RuleFor(x => x.Request.MaxExistingOverdueAmount)
            .GreaterThanOrEqualTo(0).When(x => x.Request.MaxExistingOverdueAmount.HasValue)
            .WithMessage("Maximum existing overdue cannot be negative.");
        RuleFor(x => x.Request.MaxNumberOfLenders)
            .GreaterThanOrEqualTo(0).When(x => x.Request.MaxNumberOfLenders.HasValue)
            .WithMessage("Maximum number of lenders cannot be negative.");

        RuleFor(x => x.Request.MaxBureauReportValidityInDays)
            .GreaterThan(0).When(x => x.Request.CreditBureauCheck)
            .WithMessage("Bureau report validity (days) is required when the credit bureau check is on.");
        RuleFor(x => x.Request.MaxBureauReportValidityInDays)
            .GreaterThanOrEqualTo(0).WithMessage("Bureau report validity cannot be negative.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class SaveLoanProductRulesCommandHandler(
    ILoanProductRepository loanProductRepository,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveLoanProductRulesCommand, Result<string>>
{
    public async Task<Result<string>> Handle(SaveLoanProductRulesCommand command, CancellationToken cancellationToken)
    {
        var m = command.Request;

        var rules = new LoanProductRulesData(
            m.Methodology.Trim(), m.TopupAllowed, m.MoratoriumPeriodInMonth,
            m.PartialCollectionAllowed, m.AdvanceCollectionAllowed, m.PrepaymentCollectionAllowed,
            m.MinApplicantAge, m.MaxApplicantAge, m.MinCoApplicantAge, m.MaxCoApplicantAge,
            string.IsNullOrWhiteSpace(m.ResidenceType) ? null : m.ResidenceType.Trim(),
            m.MinResidencePeriodInMonth, m.MinBusinessExperienceInMonth, m.MaxDistanceFromBranch,
            m.MaxHouseholdIncome, m.MaxFoirPercent, m.MaxHouseholdIndebtedness, m.MaxNumberOfLenders,
            m.NomineeRequired, m.GroupMembershipRequired, m.CreditBureauCheck, m.MaxBureauReportValidityInDays,
            m.MaxExistingOverdueAmount, m.WrittenOffCheck, m.KycVerificationRequired, m.DuplicateCustomerCheck,
            m.ResidenceVerificationRequired, m.GroupRecognitionTestRequired, m.NegativeLocationCheck,
            m.BankAccountVerificationRequired);

        var saved = await loanProductRepository.SetRulesAsync(command.LoanProductId, rules, command.UserId, cancellationToken);
        if (!saved)
        {
            return new RecordNotFoundError("Loan product not found for the given Id.");
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Ok("Loan product rules saved successfully.");
    }
}
#endregion
