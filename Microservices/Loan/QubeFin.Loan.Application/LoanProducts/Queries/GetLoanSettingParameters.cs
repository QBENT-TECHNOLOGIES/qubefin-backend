using FluentResults;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;
using QubeFin.Loan.Application.LoanProducts.Models;
using QubeFin.Persistence;

namespace QubeFin.Loan.Application.LoanProducts.Queries;

#region --- QUERY ---
public record GetLoanSettingParametersQuery(Guid LoanProductId)
    : IRequest<Result<List<LoanSettingParameterResponse>>>;
#endregion

#region --- VALIDATION ---
public class GetLoanSettingParametersQueryValidator
    : AbstractValidator<GetLoanSettingParametersQuery>
{
    public GetLoanSettingParametersQueryValidator()
    {
        RuleFor(x => x.LoanProductId)
            .NotEmpty()
            .WithMessage("Loan Product Id is required.");
    }
}
#endregion

#region --- HANDLER ---
internal sealed class GetLoanSettingParametersQueryHandler(QubeFinDataContext context)
    : IRequestHandler<GetLoanSettingParametersQuery, Result<List<LoanSettingParameterResponse>>>
{
    public async Task<Result<List<LoanSettingParameterResponse>>> Handle(
        GetLoanSettingParametersQuery request,
        CancellationToken cancellationToken)
    {
        var items = await context.TblLoanSettingParameters
            .AsNoTracking()
            .Where(p => p.LoanProductId == request.LoanProductId)
            .OrderBy(p => p.Tenure)
            .ThenByDescending(p => p.EffectedFrom)
            .Select(p => new LoanSettingParameterResponse(
                p.Id,
                p.LoanProductId,
                p.TenureUnit,
                p.Tenure,
                p.MinLoanAmount,
                p.MaxLoanAmount,
                p.MinInterestRate,
                p.MaxInterestRate,
                p.DefaultInterestRate,
                p.CalculationMethod,
                p.InterestAccrualFrequency,
                p.ProcessingFeePercent,
                p.ProcessingFeeSgstpercent,
                p.ProcessingFeeCgstpercent,
                p.ProcessingFeeIgstpercent,
                p.InsurancePremiumCharge,
                p.DocumentationCharge,
                p.CreditBureauCharges,
                p.ValuationCharges,
                p.LegalVerificationCharges,
                p.PenaltyCharge,
                p.ForeclosureCharge,
                p.EffectedFrom,
                p.EffectedTo
            ))
            .ToListAsync(cancellationToken);

        return Result.Ok(items);
    }
}
#endregion