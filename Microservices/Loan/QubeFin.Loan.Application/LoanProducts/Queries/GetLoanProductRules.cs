using FluentResults;
using FluentValidation;
using MediatR;
using QubeFin.Core.Results;
using QubeFin.Loan.Application.LoanProducts.Models;
using QubeFin.Loan.Persistence.Repositories;

namespace QubeFin.Loan.Application.LoanProducts.Queries;

#region --- QUERY ---
public record GetLoanProductRulesQuery(Guid LoanProductId) : IRequest<Result<LoanProductRulesModel>>;
#endregion

#region --- VALIDATION ---
public class GetLoanProductRulesQueryValidator : AbstractValidator<GetLoanProductRulesQuery>
{
    public GetLoanProductRulesQueryValidator()
    {
        RuleFor(x => x.LoanProductId).NotEmpty().WithMessage("Loan Product Id is required.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class GetLoanProductRulesQueryHandler(ILoanProductRepository loanProductRepository)
    : IRequestHandler<GetLoanProductRulesQuery, Result<LoanProductRulesModel>>
{
    public async Task<Result<LoanProductRulesModel>> Handle(GetLoanProductRulesQuery request, CancellationToken cancellationToken)
    {
        var row = await loanProductRepository.GetRulesAsync(request.LoanProductId, cancellationToken);
        if (row is null)
        {
            return new RecordNotFoundError("Loan product not found for the given Id.");
        }

        var r = row.Rules;
        return Result.Ok(new LoanProductRulesModel
        {
            LoanProductId = row.ProductId,
            LoanProductName = row.ProductName,
            Methodology = r.Methodology,
            TopupAllowed = r.TopupAllowed,
            MoratoriumPeriodInMonth = r.MoratoriumPeriodInMonth,
            PartialCollectionAllowed = r.PartialCollectionAllowed,
            AdvanceCollectionAllowed = r.AdvanceCollectionAllowed,
            PrepaymentCollectionAllowed = r.PrepaymentCollectionAllowed,
            MinApplicantAge = r.MinApplicantAge,
            MaxApplicantAge = r.MaxApplicantAge,
            MinCoApplicantAge = r.MinCoApplicantAge,
            MaxCoApplicantAge = r.MaxCoApplicantAge,
            ResidenceType = r.ResidenceType,
            MinResidencePeriodInMonth = r.MinResidencePeriodInMonth,
            MinBusinessExperienceInMonth = r.MinBusinessExperienceInMonth,
            MaxDistanceFromBranch = r.MaxDistanceFromBranch,
            MaxHouseholdIncome = r.MaxHouseholdIncome,
            MaxFoirPercent = r.MaxFoirPercent,
            MaxHouseholdIndebtedness = r.MaxHouseholdIndebtedness,
            MaxNumberOfLenders = r.MaxNumberOfLenders,
            NomineeRequired = r.NomineeRequired,
            GroupMembershipRequired = r.GroupMembershipRequired,
            CreditBureauCheck = r.CreditBureauCheck,
            MaxBureauReportValidityInDays = r.MaxBureauReportValidityInDays,
            MaxExistingOverdueAmount = r.MaxExistingOverdueAmount,
            WrittenOffCheck = r.WrittenOffCheck,
            KycVerificationRequired = r.KycVerificationRequired,
            DuplicateCustomerCheck = r.DuplicateCustomerCheck,
            ResidenceVerificationRequired = r.ResidenceVerificationRequired,
            GroupRecognitionTestRequired = r.GroupRecognitionTestRequired,
            NegativeLocationCheck = r.NegativeLocationCheck,
            BankAccountVerificationRequired = r.BankAccountVerificationRequired,
        });
    }
}
#endregion
