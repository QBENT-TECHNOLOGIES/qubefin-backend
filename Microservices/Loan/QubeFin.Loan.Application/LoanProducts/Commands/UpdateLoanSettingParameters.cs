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
public record UpdateLoanSettingParametersCommand(
    Guid LoanProductId,
    List<LoanSettingParameterRequest> Parameters,
    Guid UserId
) : IRequest<Result<string>>;
#endregion

#region --- VALIDATION ---
public class UpdateLoanSettingParametersCommandValidator
    : AbstractValidator<UpdateLoanSettingParametersCommand>
{
    public UpdateLoanSettingParametersCommandValidator()
    {
        RuleFor(x => x.LoanProductId)
            .NotEmpty().WithMessage("Loan Product Id is required.");

        RuleFor(x => x.Parameters)
            .NotNull()
            .NotEmpty().WithMessage("At least one parameter section is required.");

        RuleForEach(x => x.Parameters).ChildRules(param =>
        {
            param.RuleFor(p => p.TenureUnit)
                 .NotEmpty().WithMessage("Tenure Unit is required.")
                 .Must(v => v?.Trim().ToUpperInvariant() is "D" or "M" or "Y")
                 .WithMessage("Tenure Unit must be D (Days), M (Months), or Y (Years).");

            param.RuleFor(p => p.Tenure)
                .GreaterThan(0).WithMessage("Tenure must be greater than 0.");

            param.RuleFor(p => p.MinLoanAmount)
                .GreaterThan(0).WithMessage("Minimum Loan Amount must be greater than 0.");

            param.RuleFor(p => p.MaxLoanAmount)
                .GreaterThanOrEqualTo(p => p.MinLoanAmount)
                .WithMessage("Maximum Loan Amount must be greater than or equal to Minimum Loan Amount.");

            param.RuleFor(p => p.MinInterestRate)
                .GreaterThanOrEqualTo(0).WithMessage("Minimum Interest Rate cannot be negative.");

            param.RuleFor(p => p.MaxInterestRate)
                .GreaterThanOrEqualTo(p => p.MinInterestRate)
                .WithMessage("Maximum Interest Rate must be greater than or equal to Minimum Interest Rate.");

            param.RuleFor(p => p.DefaultInterestRate)
                 .Must((p, rate) => rate >= p.MinInterestRate && rate <= p.MaxInterestRate)
                 .WithMessage("Default Interest Rate must be between Minimum and Maximum Interest Rate.");
            param.RuleFor(p => p.MinInterestRate).LessThanOrEqualTo(100);
            param.RuleFor(p => p.MaxInterestRate).LessThanOrEqualTo(100);
            param.RuleFor(p => p.DefaultInterestRate).LessThanOrEqualTo(100);

            param.RuleFor(p => p.ProcessingFeePercent)
                .InclusiveBetween(0, 100).When(p => p.ProcessingFeePercent.HasValue);
            param.RuleFor(p => p.ProcessingFeeSGSTPercent)
                .InclusiveBetween(0, 100).When(p => p.ProcessingFeeSGSTPercent.HasValue);
            param.RuleFor(p => p.ProcessingFeeCGSTPercent)
                .InclusiveBetween(0, 100).When(p => p.ProcessingFeeCGSTPercent.HasValue);
            param.RuleFor(p => p.ProcessingFeeIGSTPercent)
                .InclusiveBetween(0, 100).When(p => p.ProcessingFeeIGSTPercent.HasValue);
            param.RuleFor(p => p.CalculationMethod)
                .NotEmpty().WithMessage("Calculation Method is required.")
                .Must(v => v?.Trim().ToUpperInvariant() is "R" or "F")
                .WithMessage("Calculation Method must be R (Reducing Balance) or F (Flat).");

            param.RuleFor(p => p.InterestAccrualFrequency)
                .NotEmpty().WithMessage("Interest Accrual Frequency is required.")
                .Must(v => v?.Trim().ToUpperInvariant() is "D" or "M")
                .WithMessage("Interest Accrual Frequency must be D (Daily) or M (Monthly).");

            param.RuleFor(p => p.EffectedFrom)
                .NotEmpty().WithMessage("Effected From date is required.");

            param.RuleFor(p => p.EffectedTo)
                .GreaterThanOrEqualTo(p => p.EffectedFrom)
                .When(p => p.EffectedTo.HasValue)
                .WithMessage("Effected To date must be greater than or equal to Effected From date.");
        });
    }
}
#endregion

#region --- HANDLER ---
internal sealed class UpdateLoanSettingParametersCommandHandler(
    QubeFinDataContext context,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateLoanSettingParametersCommand, Result<string>>
{
    public async Task<Result<string>> Handle(
        UpdateLoanSettingParametersCommand command,
        CancellationToken cancellationToken)
    {
        var product = await context.TblLoanProducts
            .FirstOrDefaultAsync(p => p.Id == command.LoanProductId, cancellationToken);

        if (product is null)
        {
            return new ValidationError("Loan Product does not exist with the given id.");
        }

        var existingParams = await context.TblLoanSettingParameters
            .Where(p => p.LoanProductId == command.LoanProductId)
            .ToListAsync(cancellationToken);

        var matchedIds = new HashSet<Guid>();

        foreach (var req in command.Parameters)
        {
            var calcMethod = req.CalculationMethod.Trim().ToUpperInvariant();
            var accrualFreq = req.InterestAccrualFrequency.Trim().ToUpperInvariant();

            var existing = (req.Id.HasValue && req.Id.Value != Guid.Empty)
                ? existingParams.FirstOrDefault(p => p.Id == req.Id.Value)
                : null;

            if (existing is not null)
            {
                matchedIds.Add(existing.Id);

                existing.TenureUnit = req.TenureUnit.Trim();
                existing.Tenure = req.Tenure;
                existing.MinLoanAmount = req.MinLoanAmount;
                existing.MaxLoanAmount = req.MaxLoanAmount;
                existing.MinInterestRate = req.MinInterestRate;
                existing.MaxInterestRate = req.MaxInterestRate;
                existing.DefaultInterestRate = req.DefaultInterestRate;
                existing.CalculationMethod = calcMethod;
                existing.InterestAccrualFrequency = accrualFreq;
                existing.ProcessingFeePercent = req.ProcessingFeePercent;
                existing.ProcessingFeeSgstpercent = req.ProcessingFeeSGSTPercent;
                existing.ProcessingFeeCgstpercent = req.ProcessingFeeCGSTPercent;
                existing.ProcessingFeeIgstpercent = req.ProcessingFeeIGSTPercent;
                existing.InsurancePremiumCharge = req.InsurancePremiumCharge;
                existing.DocumentationCharge = req.DocumentationCharge;
                existing.CreditBureauCharges = req.CreditBureauCharges;
                existing.ValuationCharges = req.ValuationCharges;
                existing.LegalVerificationCharges = req.LegalVerificationCharges;
                existing.PenaltyCharge = req.PenaltyCharge;
                existing.ForeclosureCharge = req.ForeclosureCharge;
                existing.EffectedFrom = req.EffectedFrom;
                existing.EffectedTo = req.EffectedTo;
            }
            else
            {
                context.TblLoanSettingParameters.Add(new TblLoanSettingParameter
                {
                    Id = Guid.NewGuid(),
                    LoanProductId = command.LoanProductId,
                    TenureUnit = req.TenureUnit.Trim(),
                    Tenure = req.Tenure,
                    MinLoanAmount = req.MinLoanAmount,
                    MaxLoanAmount = req.MaxLoanAmount,
                    MinInterestRate = req.MinInterestRate,
                    MaxInterestRate = req.MaxInterestRate,
                    DefaultInterestRate = req.DefaultInterestRate,
                    CalculationMethod = calcMethod,
                    InterestAccrualFrequency = accrualFreq,
                    ProcessingFeePercent = req.ProcessingFeePercent,
                    ProcessingFeeSgstpercent = req.ProcessingFeeSGSTPercent,
                    ProcessingFeeCgstpercent = req.ProcessingFeeCGSTPercent,
                    ProcessingFeeIgstpercent = req.ProcessingFeeIGSTPercent,
                    InsurancePremiumCharge = req.InsurancePremiumCharge,
                    DocumentationCharge = req.DocumentationCharge,
                    CreditBureauCharges = req.CreditBureauCharges,
                    ValuationCharges = req.ValuationCharges,
                    LegalVerificationCharges = req.LegalVerificationCharges,
                    PenaltyCharge = req.PenaltyCharge,
                    ForeclosureCharge = req.ForeclosureCharge,
                    EffectedFrom = req.EffectedFrom,
                    EffectedTo = req.EffectedTo
                });
            }
        }

        var toRemove = existingParams
            .Where(p => !matchedIds.Contains(p.Id))
            .ToList();

        if (toRemove.Count > 0)
        {
            context.TblLoanSettingParameters.RemoveRange(toRemove);
        }

        product.LastModifiedBy = command.UserId;
        product.LastModifiedOn = DateTime.UtcNow;

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Ok($"Parameters saved successfully for '{product.Name}'.");
    }

}
#endregion