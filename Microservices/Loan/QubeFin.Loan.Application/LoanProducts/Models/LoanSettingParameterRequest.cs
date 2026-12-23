namespace QubeFin.Loan.Application.LoanProducts.Models;

public class UpdateLoanSettingParametersRequest
{
    public List<LoanSettingParameterRequest> Parameters { get; set; } = [];
}

public class LoanSettingParameterRequest
{
    public Guid? Id { get; set; }
    public string TenureUnit { get; set; } = string.Empty;
    public int Tenure { get; set; }
    public decimal MinLoanAmount { get; set; }
    public decimal MaxLoanAmount { get; set; }
    public decimal MinInterestRate { get; set; }
    public decimal MaxInterestRate { get; set; }
    public decimal DefaultInterestRate { get; set; }
    public string CalculationMethod { get; set; } = string.Empty;
    public string InterestAccrualFrequency { get; set; } = string.Empty;

    public decimal? ProcessingFeePercent { get; set; }
    public decimal? ProcessingFeeSGSTPercent { get; set; }
    public decimal? ProcessingFeeCGSTPercent { get; set; }
    public decimal? ProcessingFeeIGSTPercent { get; set; }
    public decimal? InsurancePremiumCharge { get; set; }
    public decimal? DocumentationCharge { get; set; }
    public decimal? CreditBureauCharges { get; set; }
    public decimal? ValuationCharges { get; set; }
    public decimal? LegalVerificationCharges { get; set; }
    public decimal? PenaltyCharge { get; set; }
    public decimal? ForeclosureCharge { get; set; }

    public DateOnly EffectedFrom { get; set; }
    public DateOnly? EffectedTo { get; set; }
}

public record LoanSettingParameterResponse(
    Guid Id,
    Guid LoanProductId,
    string TenureUnit,
    int Tenure,
    decimal MinLoanAmount,
    decimal MaxLoanAmount,
    decimal MinInterestRate,
    decimal MaxInterestRate,
    decimal DefaultInterestRate,
    string CalculationMethod,
    string InterestAccrualFrequency,
    decimal? ProcessingFeePercent,
    decimal? ProcessingFeeSGSTPercent,
    decimal? ProcessingFeeCGSTPercent,
    decimal? ProcessingFeeIGSTPercent,
    decimal? InsurancePremiumCharge,
    decimal? DocumentationCharge,
    decimal? CreditBureauCharges,
    decimal? ValuationCharges,
    decimal? LegalVerificationCharges,
    decimal? PenaltyCharge,
    decimal? ForeclosureCharge,
    DateOnly EffectedFrom,
    DateOnly? EffectedTo
);